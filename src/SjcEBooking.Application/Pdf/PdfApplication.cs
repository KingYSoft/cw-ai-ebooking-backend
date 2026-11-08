using Abp.Extensions;
using Abp.IO;
using Abp.Timing;
using Facade;
using Microsoft.AspNetCore.Hosting;
using Sjc.Application.Pdf.Warehouse;

// using SjcEBooking.Application.Pdf.Billing;
// using SjcEBooking.Application.Pdf.Consol;
using SjcEBooking.Application.Pdf.Dto;
using SjcEBooking.Application.Pdf.Internal;
// using SjcEBooking.Application.Pdf.Shipment;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Pdf
{
    /// <summary>
    /// PDF 生成应用服务，负责协调模板解析、HTML 渲染、PDF 生成和任务落库。
    /// </summary>
    public class PdfApplication : SjcEBookingApplicationBase, IPdfApplication
    {
        private static readonly TimeSpan SuccessReuseWindow = TimeSpan.FromSeconds(10);
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> RenderLocks = new ConcurrentDictionary<string, SemaphoreSlim>();
        private readonly ISessionManager _sessionManager;
        private readonly IFacadeConfiguration _facadeConfiguration;
        private readonly Dictionary<string, IPdfBusinessDataProvider> _providers;
        private readonly PdfTemplateResolverService _templateResolver;
        private readonly PdfArtifactPathService _artifactPathService;
        private readonly PdfRenderTaskService _renderTaskService;
        private readonly PdfHtmlRenderer _htmlRenderer;
        private readonly PdfGenerator _pdfGenerator;

        /// <summary>
        /// 初始化 <see cref="PdfApplication"/> 的新实例。
        /// </summary>
        public PdfApplication(
            IRepositoryService repositoryService,
            ISessionManager sessionManager,
            IFacadeConfiguration facadeConfiguration,
            PdfTemplateResolverService templateResolver,
            PdfArtifactPathService artifactPathService,
            PdfRenderTaskService renderTaskService,
            PdfHtmlRenderer htmlRenderer,
            PdfGenerator pdfGenerator, IWebHostEnvironment webHostEnvironment)
        {
            _sessionManager = sessionManager;
            _facadeConfiguration = facadeConfiguration;
            _templateResolver = templateResolver;
            _artifactPathService = artifactPathService;
            _renderTaskService = renderTaskService;
            _htmlRenderer = htmlRenderer;
            _pdfGenerator = pdfGenerator;
            _providers = new Dictionary<string, IPdfBusinessDataProvider>(StringComparer.OrdinalIgnoreCase)
            {
                // ["PDF_SHP_000001"] = new BillOfLadingPdfDataProvider(repositoryService),
                // ["PDF_SHP_000002"] = new ArrivalNoticePdfDataProvider(repositoryService, webHostEnvironment),
                // ["PDF_SHP_000003"] = new LetterOfGuaranteePdfDataProvider(repositoryService, webHostEnvironment),
                // ["PDF_SHP_000004"] = new OceanManifestPdfDataProvider(repositoryService, webHostEnvironment),
                // ["PDF_SHP_000005"] = new AstroLineBillOfLadingPdfDataProvider(repositoryService),
                // ["PDF_SHP_000006"] = new AirWaybillPdfDataProvider(repositoryService),
                // ["PDF_INV_000001"] = new InvoicePdfDataProvider(repositoryService, webHostEnvironment),
                // ["PDF_CON_000001"] = new AirManifestPdfDataProvider(repositoryService, webHostEnvironment),
                // ["PDF_CON_000002"] = new CoverSheetPdfDataProvider(repositoryService, webHostEnvironment),
                // ["PDF_CON_000003"] = new CoverNotePdfDataProvider(repositoryService, webHostEnvironment),
                // ["PDF_INV_000002"] = new ConsolInvoicePdfDataProvider(repositoryService, webHostEnvironment),
                ["PDF_WHS_000001"] = new WhsOrderPdfDataProvider(repositoryService, webHostEnvironment),
                ["PDF_WHS_000002"] = new WhsOrderSIPdfDataProvider(repositoryService, webHostEnvironment),
                ["PDF_WHS_000003"] = new WhsOrderCRPdfDataProvider(repositoryService),
                ["PDF_WHS_000004"] = new WhsDiOrderPdfDataProvider(repositoryService, webHostEnvironment),
            };
        }

        /// <summary>
        /// 根据业务主键和模板信息生成 PDF；命中近期成功任务时优先复用已有结果。
        /// </summary>
        public async Task<PdfGenerateOutput> Generate(PdfGenerateInput input)
        {
            input ??= new PdfGenerateInput();

            var userSession = await _sessionManager.UserSession();

            //var userBranchPk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";

            var normalizedInput = NormalizeInput(input);
            var provider = ResolveProvider(normalizedInput.template_code);
            var identity = await provider.ResolveIdentityAsync(normalizedInput.business_pk);
            var resolved = _templateResolver.Resolve(normalizedInput.template_code, null, normalizedInput.version_no);
            var idempotencyKey = BuildIdempotencyKey(provider.BusinessTable, identity.BusinessPk, resolved.Template.template_code, resolved.Version.pk);

            var lockHandle = RenderLocks.GetOrAdd(idempotencyKey, _ => new SemaphoreSlim(1, 1));
            await lockHandle.WaitAsync();
            try
            {
                var reusedTask = _renderTaskService.FindReusableSuccessTask(
                    identity.BusinessPk,
                    provider.BusinessTable,
                    resolved.Template.template_code,
                    resolved.Version.pk,
                    normalizedInput.force_regenerate,
                    SuccessReuseWindow);

                if (reusedTask != null)
                {
                    return BuildOutput(reusedTask);
                }

                var stopwatch = Stopwatch.StartNew();
                try
                {

                    var renderData = await provider.BuildRenderDataAsync(identity, userSession, resolved.Version.version_no);

                    var html = !string.IsNullOrWhiteSpace(renderData.Html)
                        ? renderData.Html
                        : await _htmlRenderer.RenderAsync(resolved.Version.template_path, renderData.Model);

                    var storage = _artifactPathService.CreatePdfStoragePath(
                        resolved.Template.template_code,
                        renderData.BusinessNo.IsNullOrWhiteSpace() ? identity.BusinessPk : renderData.BusinessNo,
                        Clock.Now);

                    DirectoryHelper.CreateIfNotExists(Path.GetDirectoryName(storage.FullPath));
                    SaveHtmlArtifactIfDevelopment(storage.FullPath, html);
                    await _pdfGenerator.GenerateAsync(html, storage.FullPath);
                    stopwatch.Stop();

                    var renderTask = await _renderTaskService.SaveSuccessAsync(
                        provider.BusinessTable,
                        identity,
                        resolved,
                        renderData,
                        storage,
                        (int)stopwatch.ElapsedMilliseconds);

                    await provider.SavePdfUrlAsync(renderData.BusinessPk, renderTask.output_relative_path);
                    await CurrentUnitOfWork.SaveChangesAsync();

                    return BuildOutput(renderTask);
                }
                catch (Exception ex)
                {
                    stopwatch.Stop();
                    await _renderTaskService.SaveFailureAsync(
                        provider.BusinessTable,
                        identity,
                        resolved,
                        (int)stopwatch.ElapsedMilliseconds,
                        ex);
                    await CurrentUnitOfWork.SaveChangesAsync();
                    throw;
                }
            }
            finally
            {
                lockHandle.Release();
                if (lockHandle.CurrentCount == 1)
                {
                    RenderLocks.TryRemove(idempotencyKey, out _);
                }
            }
        }

        /// <summary>
        /// 规范化并校验生成参数。
        /// </summary>
        private PdfGenerateInput NormalizeInput(PdfGenerateInput input)
        {
            var businessPk = input.business_pk.IsNullOrWhiteSpace() ? null : input.business_pk.Trim();
            var templateCode = input.template_code.IsNullOrWhiteSpace() ? null : input.template_code.Trim();
            var versionNo = input.version_no.IsNullOrWhiteSpace() ? null : input.version_no.Trim();

            if (businessPk.IsNullOrWhiteSpace())
            {
                throw new AppException("business_pk or business_id is required.");
            }

            if (templateCode.IsNullOrWhiteSpace())
            {
                throw new AppException("template_code is required.");
            }

            return new PdfGenerateInput
            {
                business_pk = businessPk,
                template_code = templateCode,
                version_no = versionNo,
                force_regenerate = input.force_regenerate
            };
        }

        /// <summary>
        /// 根据模板编码解析对应的业务数据提供器。
        /// </summary>
        private IPdfBusinessDataProvider ResolveProvider(string templateCode)
        {
            if (_providers.TryGetValue(templateCode, out var provider))
            {
                return provider;
            }

            throw new AppException($"pdf business provider not found: {templateCode}.");
        }

        /// <summary>
        /// 将渲染任务记录转换为应用服务输出对象。
        /// </summary>
        private PdfGenerateOutput BuildOutput(PDF_RENDER_TASK renderTask)
        {
            return new PdfGenerateOutput
            {
                pdfPath = renderTask.output_relative_path
            };
        }

        /// <summary>
        /// 构建用于串行化同一份 PDF 生成请求的幂等键。
        /// </summary>
        private static string BuildIdempotencyKey(string businessTable, string businessPk, string templateCode, string versionPk)
        {
            return string.Join("|", businessTable, businessPk, templateCode, versionPk);
        }

        /// <summary>
        /// 在开发环境下将生成前的 HTML 一并落盘，便于排查模板输出。
        /// </summary>
        private void SaveHtmlArtifactIfDevelopment(string pdfFullPath, string html)
        {
            if (!_facadeConfiguration.IsDevelopment)
            {
                return;
            }

            _artifactPathService.SaveHtmlArtifact(pdfFullPath, html);
        }
    }
}
