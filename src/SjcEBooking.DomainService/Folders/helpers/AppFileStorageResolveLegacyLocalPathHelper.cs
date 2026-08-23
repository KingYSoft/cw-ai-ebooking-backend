using Facade;
using SjcEBooking.DomainService.Folders;
using System;
using System.IO;

namespace SjcEBooking.DomainService.Folders
{
    /// <summary>
    /// 解析数据库中历史遗留的 PDF 和 EDOC 静态文件路径，并确保物理路径不能逃逸 Web 根目录。
    /// </summary>
    internal static class AppFileStorageResolveLegacyLocalPathHelper
    {
        /// <summary>
        /// 识别以 /files/pdf/ 或 /files/edoc/ 开头的历史 URL，并解析为受目录边界保护的物理路径。
        /// 非本地静态文件路径返回 <see langword="false"/>，交由 Blob Container 处理；
        /// 已识别但不安全的路径直接拒绝，禁止降级为 Blob Key。
        /// </summary>
        /// <param name="appFolders">应用文件目录配置。</param>
        /// <param name="filePath">数据库保存的文件路径。</param>
        /// <param name="physicalPath">解析成功的本地文件绝对路径。</param>
        /// <returns>是否为合法的历史本地文件路径。</returns>
        public static bool TryResolve(IAppFolders appFolders, string filePath, out string physicalPath)
        {
            physicalPath = null;
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return false;
            }

            var normalizedPath = filePath.Trim().Replace('\\', '/');
            if (!normalizedPath.StartsWith("/files/pdf/", StringComparison.OrdinalIgnoreCase)
                && !normalizedPath.StartsWith("/files/edoc/", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var relativePath = normalizedPath.TrimStart('/');
            var segments = relativePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            foreach (var segment in segments)
            {
                if (segment is "." or "..")
                {
                    throw new AppException("File path is invalid.");
                }
            }

            try
            {
                var webRootFullPath = Path.GetFullPath(appFolders.WebRootPath);
                var candidatePath = Path.GetFullPath(Path.Combine(
                    webRootFullPath,
                    relativePath.Replace('/', Path.DirectorySeparatorChar)));
                var webRootPrefix = Path.EndsInDirectorySeparator(webRootFullPath)
                    ? webRootFullPath
                    : webRootFullPath + Path.DirectorySeparatorChar;
                var pathComparison = OperatingSystem.IsWindows()
                    ? StringComparison.OrdinalIgnoreCase
                    : StringComparison.Ordinal;
                if (!candidatePath.StartsWith(webRootPrefix, pathComparison))
                {
                    throw new AppException("File path is invalid.");
                }

                physicalPath = candidatePath;
                return true;
            }
            catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
            {
                throw new AppException("File path is invalid.");
            }
        }
    }
}
