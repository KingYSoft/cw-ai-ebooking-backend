

using SjcEBooking.Application.Pdf.Internal;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Folders;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sjc.Application.Pdf.Internal
{
    internal abstract class PdfBusinessDataProviderBase : IPdfBusinessDataProvider
    {
        /// <summary>
        /// 获取当前提供器对应的业务表名。
        /// </summary>
        public abstract string BusinessTable { get; }

        /// <summary>
        /// 获取当前提供器支持的模板编码。
        /// </summary>
        public abstract string TemplateCode { get; }
        /// <summary>
        /// 根据输入的业务标识解析业务主体信息。
        /// </summary>
        public abstract Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk);

        /// <summary>
        /// 构建渲染 PDF 模板所需的模型和元数据。
        /// </summary>
        public abstract Task<PdfBusinessRenderData> BuildRenderDataAsync(PdfBusinessIdentity identity, UserSessionInfoDto session, string versionNo);

        /// <summary>
        /// 将生成后的 PDF 地址回写到业务实体。
        /// </summary>
        public abstract Task SavePdfUrlAsync(string businessPk, string pdfUrl);

        public abstract Task<string> SaveEDocsAsync(PdfBusinessIdentity identity, string templateCode, string templateName, string pdfUrl, string fileName, UserSessionInfoDto userSession);

        public abstract string GenFileName(PdfBusinessIdentity identity);

        /// <summary>
        /// safe file name
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected static string Sanitize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "UNKNOWN";
            }

            return Regex.Replace(value.Trim(), "[^A-Za-z0-9_-]", "_");
        }

        /// <summary>
        /// 按 Azure Blob 路径段规则清洗最终保存的 PDF 文件名。
        /// </summary>
        protected static string SanitizeBlobSegment(string fileName)
        {
            return AppBlobPath.SanitizeBlobSegment(fileName);
        }
    }
}
