using Abp.Timing;
using Facade;
using Microsoft.AspNetCore.Hosting;
using Sjc.Application.Pdf.Internal;
using SjcEBooking.Application.Pdf.Internal;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sjc.Application.Pdf.Warehouse
{
    internal class WhsOrderCRPdfDataProvider : PdfBusinessDataProviderBase
    {
        private readonly IRepositoryService _repositoryService;
        public WhsOrderCRPdfDataProvider(IRepositoryService repositoryService)
        {
            _repositoryService = repositoryService;
        }

        public override string BusinessTable => "WHS";
        public override string TemplateCode => "PDF_WHS_000003";

        /// <summary>
        /// 根据 WHS_ORDER.pk 获取业务身份。
        /// </summary>
        public override Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk)
        {
            if (string.IsNullOrWhiteSpace(businessPk))
                throw new AppException("WHS Order PK can not be empty.");

            var orderPk = businessPk.Trim();

            var order = _repositoryService.EbookingWhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefault(x => x.pk == orderPk && x.wso_is_cancelled == 0);

            if (order == null)
            {
                throw new AppException($"WHS Order not found. PK: {orderPk}");
            }

            return Task.FromResult(new PdfBusinessIdentity
            {
                Id = order.Id,
                BusinessPk = order.pk,
                BusinessNo = order.wso_consign_no,
                SourceEntity = order
            });
        }

        /// <summary>
        /// 构建 Cargo Receipt PDF 数据。
        /// </summary>
        public override Task<PdfBusinessRenderData> BuildRenderDataAsync(PdfBusinessIdentity identity, UserSessionInfoDto session, string versionNo)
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

            #region 1. 查询 Container

            var containers = _repositoryService.WhsOrderContainerRepository
                .GetAllReadonly()
                .Where(x =>
                    x.whs_order_pk == order.pk &&
                    x.is_cancel == 0)
                .OrderBy(x => x.Id)
                .ToList();

            #endregion

            #region 2. 查询 WHS Order Item

            var orderItems = _repositoryService.EbookingWhsOrderItemRepository
                .GetAllReadonly()
                .Where(x => x.woi_parent_id == order.pk && x.woi_parent_table == "WHS")
                .ToList();

            #endregion

            #region 3. 构建 PDF Model

            var model = WhsOrderCRPdfTemplateFactory.Build(
                order,
                _repositoryService,
                containers,
                orderItems);

            #endregion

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
        /// 不回写 WHS_ORDER PDF URL。
        /// </summary>
        public override Task SavePdfUrlAsync(
            string businessPk,
            string pdfUrl)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// 独立文件名，不覆盖历史版本。
        /// </summary>
        public override string GenFileName(
            PdfBusinessIdentity identity)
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
                           int.TryParse(
                               match.Groups[1].Value,
                               out var v)
                        ? v
                        : 0;
                })
                .DefaultIfEmpty(0)
                .Max();

            var nextVersion = maxVersion + 1;

            var fileName =
                $"CR_{orderNo}_v{nextVersion}_{Clock.Now:yyyyMMddHHmmss}.pdf";

            return SanitizeBlobSegment(fileName);
        }

        /// <summary>
        /// 保存 PDF 文件记录到 WHS_E_DOCS。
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
                    x.pk == identity.BusinessPk &&
                    x.wso_is_cancelled == 0);

            if (order == null)
                throw new AppException("WHS Order not found.");

            var pk = Guid.NewGuid().ToString();

            var entity = new WHS_E_DOCS
            {
                pk = pk,

                parent_table = BusinessTable,

                related_key = identity.BusinessPk,

                file_name = SanitizeBlobSegment(fileName),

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

            await _repositoryService.WhsEDocsRepository.InsertAndGetIdAsync(entity);

            return pk;
        }
    }
}