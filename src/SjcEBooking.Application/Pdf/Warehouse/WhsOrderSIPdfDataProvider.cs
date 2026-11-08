using Abp.Timing;
using Facade;
using Microsoft.AspNetCore.Hosting;
using Sjc.Application.Pdf.Internal;
using SjcEBooking.Application.Pdf.Internal;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sjc.Application.Pdf.Warehouse
{
    internal class WhsOrderSIPdfDataProvider : PdfBusinessDataProviderBase
    {
        private readonly IRepositoryService _repositoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public WhsOrderSIPdfDataProvider(IRepositoryService repositoryService, IWebHostEnvironment webHostEnvironment)
        {
            _repositoryService = repositoryService;
            _webHostEnvironment = webHostEnvironment;
        }

        public override string BusinessTable => "WHS";

        public override string TemplateCode => "PDF_WHS_000002";

        /// <summary>
        /// 根据 WHS_ORDER.pk 获取业务身份
        /// </summary>
        public override Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk)
        {
            if (string.IsNullOrWhiteSpace(businessPk))
                throw new AppException("WHS Order PK can not be empty.");

            var orderPk = businessPk.Trim();

            var order = _repositoryService.EbookingWhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefault(x =>
                    x.pk == orderPk &&
                    x.wso_is_cancelled == 0);

            if (order == null)
                throw new AppException(
                    $"WHS Order not found. PK: {orderPk}");

            return Task.FromResult(new PdfBusinessIdentity
            {
                Id = order.Id,
                BusinessPk = order.pk,
                BusinessNo = order.wso_consign_no,
                SourceEntity = order
            });
        }

        /// <summary>
        /// 构建 Shipping Instruction PDF 数据
        /// </summary>
        public override Task<PdfBusinessRenderData> BuildRenderDataAsync(
            PdfBusinessIdentity identity,
            UserSessionInfoDto session,
            string versionNo)
        {
            if (identity == null)
                throw new AppException("PDF identity can not be empty.");

            var order = identity.SourceEntity as EBOOKING_WHS_ORDER
                ?? _repositoryService.EbookingWhsOrderRepository
                    .GetAllReadonly()
                    .FirstOrDefault(x =>
                        x.pk == identity.BusinessPk &&
                        x.wso_is_cancelled == 0);

            if (order == null)
                throw new AppException("WHS Order not found.");

            var model = WhsOrderSIPdfTemplateFactory.Build(_repositoryService, order, session);

            return Task.FromResult(new PdfBusinessRenderData
            {
                BusinessTable = BusinessTable,
                BusinessPk = order.pk,
                BusinessNo = order.wso_consign_no,
                TemplateCode = TemplateCode,
                Model = model
            });
        }

        /// <summary>
        /// 不回写 WHS_ORDER PDF URL
        /// </summary>
        public override Task SavePdfUrlAsync(
            string businessPk,
            string pdfUrl)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// 生成独立文件名，不覆盖历史文件
        /// </summary>
        public override string GenFileName(PdfBusinessIdentity identity)
        {
            var orderNo = Sanitize(
                string.IsNullOrWhiteSpace(identity.BusinessNo)
                    ? "WSO"
                    : identity.BusinessNo);

            var existingFiles = _repositoryService.WhsEDocsRepository
                .GetAllReadonly()
                .Where(x =>
                    x.related_key == identity.BusinessPk &&
                    x.file_type == TemplateCode)
                .Select(x => x.file_name)
                .ToList();

            var maxVersion = existingFiles
                .Select(fileName =>
                {
                    if (string.IsNullOrWhiteSpace(fileName))
                        return 0;

                    var match = Regex.Match(
                        fileName,
                        @"_v(\d+)_\d{14}\.pdf$",
                        RegexOptions.IgnoreCase);

                    return match.Success &&
                           int.TryParse(match.Groups[1].Value, out var v)
                        ? v
                        : 0;
                })
                .DefaultIfEmpty(0)
                .Max();

            var nextVersion = maxVersion + 1;

            var fileName =
                $"SI_{orderNo}_v{nextVersion}_{Clock.Now:yyyyMMddHHmmss}.pdf";

            return SanitizeBlobSegment(fileName);
        }

        /// <summary>
        /// 保存到 WHS_E_DOCS
        /// </summary>
        public override async Task<string> SaveEDocsAsync(
            PdfBusinessIdentity identity,
            string templateCode,
            string templateName,
            string pdfUrl,
            string fileName,
            UserSessionInfoDto userSession)
        {
            var order = _repositoryService.EbookingWhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefault(x =>
                    x.pk == identity.BusinessPk);

            if (order == null)
                throw new AppException("WHS Order not found.");

            var pk = Guid.NewGuid().ToString();

            var entity = new WHS_E_DOCS
            {
                pk = pk,

                // 必须与 PdfApplication 复用查询一致
                parent_table = BusinessTable,
                related_key = identity.BusinessPk,

                file_name = SanitizeBlobSegment(fileName),

                // 必须与 PdfApplication 查询的 file_type 一致
                file_type = templateCode,

                file_path = pdfUrl,
                ref_no = identity.BusinessNo,

                received_time = Clock.Now,

                //company_pk = userSession?.company_pk,
                //department_pk = userSession?.dept_pk,
                //branch_pk = userSession?.branch_pk,

                //remarks = identity.pdfType,

                file_type_code = "WSO",
                file_type_name = templateName,

                warehouse_pk = order.wso_warehouse_pk
            };

            await _repositoryService.WhsEDocsRepository
                .InsertAndGetIdAsync(entity);

            return pk;
        }
    }
}
