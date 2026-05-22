using Abp.Dependency;
using Abp.Extensions;
using Abp.IO;
using SjcEBooking.DomainService.Folders;
using System;
using System.IO;
using System.Text;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 在配置的存储根目录下构建并维护 PDF 相关产物路径。
    /// </summary>
    public class PdfArtifactPathService : ITransientDependency
    {
        private const string OutputPrefix = "/files/pdf/";
        private readonly IAppFolders _appFolders;

        /// <summary>
        /// 初始化 <see cref="PdfArtifactPathService"/> 的新实例。
        /// </summary>
        public PdfArtifactPathService(IAppFolders appFolders)
        {
            _appFolders = appFolders;
        }

        /// <summary>
        /// 为一次新的渲染操作创建 PDF 存储信息。
        /// </summary>
        public PdfArtifactPathInfo CreatePdfStoragePath(string templateCode, string businessNo, DateTime now)
        {
            var storage = PdfStoragePathBuilder.Build(
                _appFolders.FilePdfFolder,
                templateCode,
                businessNo,
                now,
                "pdf");

            return new PdfArtifactPathInfo
            {
                FileName = storage.FileName,
                FullPath = storage.FullPath,
                StorageRelativePath = storage.RelativePath,
                OutputRelativePath = $"{OutputPrefix}{storage.RelativePath.Replace('\\', '/')}"
            };
        }

        /// <summary>
        /// 将输出 URL 或相对路径还原为 PDF 物理文件路径。
        /// </summary>
        public string BuildFullPdfPath(string relativePath)
        {
            if (relativePath.IsNullOrWhiteSpace())
            {
                return null;
            }

            var normalized = relativePath.Replace('\\', '/').Trim().TrimStart('/');
            if (normalized.StartsWith("files/pdf/", StringComparison.OrdinalIgnoreCase))
            {
                normalized = normalized.Substring("files/pdf/".Length);
            }

            return Path.Combine(_appFolders.FilePdfFolder, normalized.Replace('/', Path.DirectorySeparatorChar));
        }

        /// <summary>
        /// 构建与生成 PDF 同目录、同文件名的 HTML 物理路径。
        /// </summary>
        public string BuildFullHtmlPath(string pdfFullPath)
        {
            if (pdfFullPath.IsNullOrWhiteSpace())
            {
                return null;
            }

            return Path.ChangeExtension(pdfFullPath, ".html");
        }

        /// <summary>
        /// 将渲染后的 HTML 保存到 PDF 同目录下，便于开发环境排查问题。
        /// </summary>
        public void SaveHtmlArtifact(string pdfFullPath, string html)
        {
            var htmlFullPath = BuildFullHtmlPath(pdfFullPath);
            if (htmlFullPath.IsNullOrWhiteSpace())
            {
                return;
            }

            DirectoryHelper.CreateIfNotExists(Path.GetDirectoryName(htmlFullPath));
            File.WriteAllText(htmlFullPath, html ?? string.Empty, Encoding.UTF8);
        }
    }

    /// <summary>
    /// 描述生成后的 PDF 产物对应的物理路径和相对路径。
    /// </summary>
    public class PdfArtifactPathInfo
    {
        /// <summary>
        /// 获取或设置生成后的文件名。
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 获取或设置生成 PDF 的完整物理路径。
        /// </summary>
        public string FullPath { get; set; }

        /// <summary>
        /// 获取或设置存储相对路径。
        /// </summary>
        public string StorageRelativePath { get; set; }

        /// <summary>
        /// 获取或设置返回给调用方的输出相对 URL。
        /// </summary>
        public string OutputRelativePath { get; set; }
    }
}
