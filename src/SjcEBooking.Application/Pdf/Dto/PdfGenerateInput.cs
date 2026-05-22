namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// PDF 生成请求参数。
    /// </summary>
    public class PdfGenerateInput
    {
        /// <summary>
        /// 获取或设置业务数据的字符串主键。
        /// </summary>
        public string business_pk { get; set; }

        /// <summary>
        /// 获取或设置模板编码。
        /// </summary>
        public string template_code { get; set; }

        /// <summary>
        /// 获取或设置模板版本号；为空时使用当前已发布的默认版本。
        /// </summary>
        public string version_no { get; set; }

        /// <summary>
        /// 获取或设置是否强制重新生成，忽略近期成功结果复用。
        /// </summary>
        public bool force_regenerate { get; set; }
    }
}
