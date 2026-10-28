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
using System.Threading.Tasks;

namespace Sjc.Application.Pdf.Warehouse
{
    internal class WhsOrderPdfDataProvider : PdfBusinessDataProviderBase
    {
        private readonly IRepositoryService _repositoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public WhsOrderPdfDataProvider(IRepositoryService repositoryService, IWebHostEnvironment webHostEnvironment)
        {
            _repositoryService = repositoryService;
            _webHostEnvironment = webHostEnvironment;
        }

        public override string BusinessTable => "WHS"; // warehouse_order
        public override string TemplateCode => "PDF_WHS_000001";
        public override Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk)
        {
            if (string.IsNullOrWhiteSpace(businessPk))
            {
                throw new AppException("warehouse order pk cannot be empty.");
            }

            businessPk = businessPk.Trim();

            var entity = _repositoryService.EbookingWhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefault(x =>
                    x.pk == businessPk &&
                    x.wso_is_cancelled == 0);

            if (entity == null)
            {
                throw new AppException($"warehouse order [{businessPk}] not found.");
            }

            return Task.FromResult(new PdfBusinessIdentity
            {
                Id = entity.Id,
                BusinessPk = entity.pk,
                BusinessNo = entity.wso_consign_no,
                SourceEntity = entity
            });
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="identity"></param>
        /// <param name="session"></param>
        /// <param name="versionNo"></param>
        /// <returns></returns>
        /// <exception cref="AppException"></exception>
        public override async Task<PdfBusinessRenderData> BuildRenderDataAsync(PdfBusinessIdentity identity, UserSessionInfoDto session, string versionNo)
        {

            var order = identity.SourceEntity as EBOOKING_WHS_ORDER
                ?? _repositoryService.EbookingWhsOrderRepository.GetAllReadonly()
                    .FirstOrDefault(x => x.pk == identity.BusinessPk);

            if (order == null)
            {
                throw new AppException("warehouse order not found.");
            }


            await Task.CompletedTask;

            return new PdfBusinessRenderData
            {
                BusinessTable = BusinessTable,
                BusinessPk = order.pk,
                BusinessNo = order.wso_consign_no,
                TemplateCode = TemplateCode,
                Model = WhsOrderPdfTemplateFactory.Build(_repositoryService, order, session, _webHostEnvironment.ContentRootPath)
            };
        }

        public override Task SavePdfUrlAsync(string businessPk, string pdfUrl)
        {
            // No-op for now; invoice PDFs don't need to write back a URL to the draft line
            return Task.CompletedTask;
        }
        public override string GenFileName(PdfBusinessIdentity identity)
        {
            var dd = Sanitize(string.IsNullOrWhiteSpace(identity.BusinessNo) ? "WSO" : identity.BusinessNo);

            var existingFiles = _repositoryService.WhsEDocsRepository
                .GetAllReadonly()
                .Where(x => x.related_key == identity.BusinessPk && x.file_type == TemplateCode)
                .Select(x => x.file_name)
                .ToList();

            // 从历史文件名解析版本号，取最大值
            var maxVersion = existingFiles
                .Select(fileName =>
                {
                    if (string.IsNullOrWhiteSpace(fileName))
                        return 0;

                    var match = System.Text.RegularExpressions.Regex.Match(
                        fileName,
                        @"_v(\d+)_\d{14}\.pdf$",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                    if (match.Success &&
                        int.TryParse(match.Groups[1].Value, out var version))
                    {
                        return version;
                    }

                    return 0;
                })
                .DefaultIfEmpty(0)
                .Max();

            var nextVersion = maxVersion + 1;

            var fileName = $"SO_{dd}_v{nextVersion}_{DateTime.Now:yyyyMMddHHmmss}.pdf";

            return SanitizeBlobSegment(fileName);
        }
        public override async Task<string> SaveEDocsAsync(PdfBusinessIdentity identity,string templateCode, string templateName, string pdfUrl, string fileName, UserSessionInfoDto userSession)
        {
            //找whs_order

            var order = _repositoryService.EbookingWhsOrderRepository.GetAllReadonly().Where(a => a.pk == identity.BusinessPk).FirstOrDefault() ?? new EBOOKING_WHS_ORDER();

            // 写入 eDoc
            var pk = Guid.NewGuid().ToString();
            var entity = new WHS_E_DOCS
            {
                pk = pk,
                parent_table = "WSO",
                related_key = identity.BusinessPk,  // 关联 主表
                file_name = SanitizeBlobSegment(fileName),
                file_type = templateCode,
                file_path = pdfUrl,
                ref_no = identity.BusinessNo,
                received_time = Clock.Now,
                //company_pk = userSession.company_pk,
                //department_pk = userSession.dept_pk,
                //branch_pk = userSession.branch_pk,
                //remarks = identity.pdfType,
                file_type_code = "WSO",
                file_type_name = templateName,
                warehouse_pk = order.wso_warehouse_pk
            };
            _ = await _repositoryService.WhsEDocsRepository.InsertAndGetIdAsync(entity);
            return pk;
        }
    }
}
