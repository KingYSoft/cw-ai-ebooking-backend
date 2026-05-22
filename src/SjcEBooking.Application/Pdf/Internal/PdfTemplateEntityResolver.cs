using Abp.Extensions;
using Facade;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;
using System.Linq;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 为 PDF 生成请求选择最终生效的模板和已发布版本。
    /// </summary>
    public static class PdfTemplateEntityResolver
    {
        /// <summary>
        /// 按分公司优先级和可选版本号解析当前生效的模板及版本。
        /// </summary>
        public static PdfResolvedTemplateEntity Resolve(
            IEnumerable<PDF_TEMPLATE> templates,
            IEnumerable<PDF_TEMPLATE_VERSION> versions,
            string templateCode,
            string branchPk,
            string versionNo)
        {
            var normalizedTemplateCode = templateCode.IsNullOrWhiteSpace() ? null : templateCode.Trim();
            if (normalizedTemplateCode.IsNullOrWhiteSpace())
            {
                throw new AppException("template code is required.");
            }

            var normalizedBranchPk = branchPk.IsNullOrWhiteSpace() ? null : branchPk.Trim();
            var normalizedVersionNo = versionNo.IsNullOrWhiteSpace() ? null : versionNo.Trim();

            var candidates = (templates ?? new List<PDF_TEMPLATE>())
                .Where(x => x != null
                    && x.is_active == 1
                    && string.Equals(x.template_code, normalizedTemplateCode, System.StringComparison.OrdinalIgnoreCase))
                .ToList();

            var template = candidates.FirstOrDefault(x => !x.branch_pk.IsNullOrWhiteSpace()
                && string.Equals(x.branch_pk, normalizedBranchPk, System.StringComparison.OrdinalIgnoreCase))
                ?? candidates.FirstOrDefault(x => x.branch_pk.IsNullOrWhiteSpace());

            if (template == null)
            {
                throw new AppException($"pdf template not found: {normalizedTemplateCode}.");
            }

            var versionCandidates = (versions ?? new List<PDF_TEMPLATE_VERSION>())
                .Where(x => x != null
                    && x.is_published == "Y"
                    && string.Equals(x.template_pk, template.pk, System.StringComparison.OrdinalIgnoreCase))
                .ToList();

            var version = normalizedVersionNo.IsNullOrWhiteSpace()
                ? versionCandidates.OrderByDescending(x => x.sort_no).ThenByDescending(x => x.version_no).FirstOrDefault()
                : versionCandidates.FirstOrDefault(x => string.Equals(x.version_no, normalizedVersionNo, System.StringComparison.OrdinalIgnoreCase));

            if (version == null)
            {
                if (normalizedVersionNo.IsNullOrWhiteSpace())
                {
                    throw new AppException($"published pdf template version not found: {normalizedTemplateCode}.");
                }

                throw new AppException($"published pdf template version not found: {normalizedTemplateCode}/{normalizedVersionNo}.");
            }

            return new PdfResolvedTemplateEntity
            {
                Template = template,
                Version = version
            };
        }
    }

    /// <summary>
    /// 保存解析后的模板主表和模板版本实体。
    /// </summary>
    public class PdfResolvedTemplateEntity
    {
        /// <summary>
        /// 获取或设置解析后的模板主表。
        /// </summary>
        public PDF_TEMPLATE Template { get; set; }

        /// <summary>
        /// 获取或设置解析后的已发布模板版本。
        /// </summary>
        public PDF_TEMPLATE_VERSION Version { get; set; }
    }
}
