using System;
using System.IO;
using System.Text.RegularExpressions;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 表示 PDF 相关产物生成后的存储路径信息。
    /// </summary>
    public class PdfStoragePathOutput
    {
        /// <summary>
        /// 获取或设置年月目录名。
        /// </summary>
        public string FolderName { get; set; }

        /// <summary>
        /// 获取或设置存储相对路径。
        /// </summary>
        public string RelativePath { get; set; }

        /// <summary>
        /// 获取或设置完整物理路径。
        /// </summary>
        public string FullPath { get; set; }

        /// <summary>
        /// 获取或设置生成后的文件名。
        /// </summary>
        public string FileName { get; set; }
    }

    /// <summary>
    /// 根据模板和业务标识生成稳定的 PDF 存储路径。
    /// </summary>
    public static class PdfStoragePathBuilder
    {
        /// <summary>
        /// 为生成产物构建存储路径信息。
        /// </summary>
        public static PdfStoragePathOutput Build(string pdfRootFolder, string templateCode, string businessNo, DateTime now, string extension)
        {
            var safeTemplateCode = Sanitize(templateCode);
            var safeBusinessNo = Sanitize(businessNo);
            var safeExtension = string.IsNullOrWhiteSpace(extension) ? "pdf" : extension.Trim('.').ToLowerInvariant();
            var folderName = now.ToString("yyyyMM");
            var fileName = $"{safeTemplateCode}_{safeBusinessNo}_{now:yyyyMMddHHmmss}.{safeExtension}";
            var relativePath = Path.Combine(folderName, fileName);
            var fullPath = Path.Combine(pdfRootFolder, relativePath);

            return new PdfStoragePathOutput
            {
                FolderName = folderName,
                RelativePath = relativePath,
                FullPath = fullPath,
                FileName = fileName
            };
        }

        /// <summary>
        /// 将不安全的文件名字符转换为下划线安全格式。
        /// </summary>
        private static string Sanitize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "UNKNOWN";
            }

            return Regex.Replace(value.Trim(), "[^A-Za-z0-9_-]", "_");
        }
    }
}
