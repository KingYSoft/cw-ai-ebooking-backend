using Sjc.DomainService.Folders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Folders
{
    /// <summary>
    /// 统一构建并校验永久业务文件使用的 Blob Key。
    /// </summary>
    public static class AppBlobPath
    {
        /// <summary>
        /// 将新业务规则下的 Blob Key 规范化为 provider 无关的 Blob Key。
        /// </summary>
        public static string NormalizeBlobName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Blob path can not be empty.", nameof(value));
            }

            var trimmed = value.Trim();
            if (trimmed.Contains(':', StringComparison.Ordinal))
            {
                throw new ArgumentException("Blob path must be a relative key.", nameof(value));
            }

            var normalized = trimmed.Replace('\\', '/').TrimStart('/');

            var segments = normalized.Split('/').Select(x => SanitizeBlobSegment(x));

            return string.Join('/', segments);
        }

        /// <summary>
        /// 按 Module/Department/Function/Ref Number/File name 规则创建 Blob Key。
        /// Env 由 Blob 容器承载，不包含在 Blob Key 中。
        /// </summary>
        /// <param name="module">文件所属业务模块。</param>
        /// <param name="department">部门编码；Warehouse 模块暂时允许为空。</param>
        /// <param name="function">文件所属业务功能。</param>
        /// <param name="refNumber">关联主表的唯一业务编码。</param>
        /// <param name="originalFileName">原始文件名。</param>
        /// <returns>安全且符合业务目录规则的 Blob Key。</returns>
        public static string BuildUploadBlobName(
            AppBlobModule module,
            string department,
            AppBlobFunction function,
            string refNumber,
            string originalFileName)
        {
            if (!Enum.IsDefined(module))
            {
                throw new ArgumentOutOfRangeException(nameof(module), module, "Blob module is not supported.");
            }
            if (string.IsNullOrWhiteSpace(department)
                && module != AppBlobModule.Warehouse)
            {
                throw new ArgumentException("Blob department can not be empty.", nameof(department));
            }
            if (!Enum.IsDefined(function))
            {
                throw new ArgumentOutOfRangeException(nameof(function), function, "Blob function is not supported.");
            }
            if (string.IsNullOrWhiteSpace(refNumber))
            {
                throw new ArgumentException("Blob ref number can not be empty.", nameof(refNumber));
            }
            if (string.IsNullOrWhiteSpace(originalFileName))
            {
                throw new ArgumentException("Blob file name can not be empty.", nameof(originalFileName));
            }

            var pathSegments = new List<string> { module.ToString().ToLowerInvariant() };
            if (!string.IsNullOrWhiteSpace(department))
            {
                pathSegments.Add(SanitizeBlobSegment(department));
            }
            pathSegments.Add(function.ToString().ToLowerInvariant());
            pathSegments.Add(SanitizeBlobSegment(refNumber));
            pathSegments.Add(SanitizeBlobSegment(originalFileName));
            return NormalizeBlobName(string.Join('/', pathSegments));

        }

        /// <summary>
        /// 将单个业务路径参数转换为安全的 Azure Blob 路径段。
        /// </summary>
        /// <param name="value">已完成必填校验的原始路径段。</param>
        /// <returns>仅保留字母、数字、下划线、连字符和点号的安全路径段。</returns>
        public static string SanitizeBlobSegment(string value)
        {
            var trimmed = value.Trim();
            var sanitized = new StringBuilder(trimmed.Length);
            foreach (var character in trimmed)
            {
                sanitized.Append(char.IsLetterOrDigit(character) || character is '_' or '-' or '.'
                    ? character
                    : '_');
            }

            return sanitized.ToString();
        }

    }
}
