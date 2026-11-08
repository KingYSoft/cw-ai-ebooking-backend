using SjcEBooking.DomainService.Authorization.Session.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 提供渲染 PDF 所需的业务数据。
    /// </summary>
    internal interface IPdfBusinessDataProvider
    {
        /// <summary>
        /// 获取当前提供器对应的业务表名。
        /// </summary>
        string BusinessTable { get; }

        /// <summary>
        /// 获取当前提供器支持的模板编码。
        /// </summary>
        string TemplateCode { get; }

        /// <summary>
        /// 根据输入的业务标识解析业务主体信息。
        /// </summary>
        Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk);

        /// <summary>
        /// 构建渲染 PDF 模板所需的模型和元数据。
        /// </summary>
        Task<PdfBusinessRenderData> BuildRenderDataAsync(PdfBusinessIdentity identity, UserSessionInfoDto session, string versionNo);

        /// <summary>
        /// 将生成后的 PDF 地址回写到业务实体。
        /// </summary>
        Task SavePdfUrlAsync(string businessPk, string pdfUrl);
    }

    /// <summary>
    /// 标识一次 PDF 生成请求对应的业务实体。
    /// </summary>
    internal class PdfBusinessIdentity
    {
        /// <summary>
        /// 获取或设置数字主键。
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 获取或设置字符串业务主键。
        /// </summary>
        public string BusinessPk { get; set; }

        /// <summary>
        /// 获取或设置用于生成文件名的业务编号。
        /// </summary>
        public string BusinessNo { get; set; }

        /// <summary>
        /// 获取或设置原始业务实体。
        /// </summary>
        public object SourceEntity { get; set; }
    }

    /// <summary>
    /// 封装渲染并持久化 PDF 所需的全部数据。
    /// </summary>
    internal class PdfBusinessRenderData
    {
        /// <summary>
        /// 获取或设置字符串业务主键。
        /// </summary>
        public string BusinessPk { get; set; }

        /// <summary>
        /// 获取或设置来源业务表名。
        /// </summary>
        public string BusinessTable { get; set; }

        /// <summary>
        /// 获取或设置用于生成文件名的业务编号。
        /// </summary>
        public string BusinessNo { get; set; }

        /// <summary>
        /// 获取或设置用于渲染的模板编码。
        /// </summary>
        public string TemplateCode { get; set; }

        /// <summary>
        /// 获取或设置 Razor 模板模型。
        /// </summary>
        public object Model { get; set; }

        /// <summary>
        /// 获取或设置已经拼接完成的 HTML。
        /// 如果该字段有值，则 PdfApplication 不再走 Razor 渲染。
        /// 当前只有 consol invoice用得到
        /// </summary>
        public string Html { get; set; }
    }
}
