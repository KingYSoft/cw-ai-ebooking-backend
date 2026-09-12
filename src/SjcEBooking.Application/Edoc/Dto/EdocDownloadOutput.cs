using System.IO;

namespace SjcEBooking.Application.Edoc.Dto
{
    /// <summary>eBooking 文档下载输出。</summary>
    public class EdocDownloadOutput
    {
        /// <summary>文件名。</summary>
        public string file_name { get; set; }

        /// <summary>文件内容。</summary>
        public Stream content { get; set; }
    }
}
