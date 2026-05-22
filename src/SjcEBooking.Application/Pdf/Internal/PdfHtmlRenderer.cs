using Abp.Dependency;
using Abp.Extensions;
using Facade;
using RazorLight;
using SjcEBooking.DomainService.Folders;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 将基于 Razor 的 PDF 模板渲染为 HTML 字符串。
    /// </summary>
    public class PdfHtmlRenderer : ITransientDependency
    {
        private static readonly ConcurrentDictionary<string, RazorLightEngine> RazorEngines = new ConcurrentDictionary<string, RazorLightEngine>(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, string> TemplateRootCache = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, string> TemplateKeyCache = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private readonly IAppFolders _appFolders;

        /// <summary>
        /// 初始化 <see cref="PdfHtmlRenderer"/> 的新实例。
        /// </summary>
        public PdfHtmlRenderer(IAppFolders appFolders)
        {
            _appFolders = appFolders;
        }

        /// <summary>
        /// 使用指定模型将模板渲染为 HTML。
        /// </summary>
        public async Task<string> RenderAsync(string templatePath, object model)
        {
            var templateRoot = GetTemplateProjectRootPath();
            var templateKey = ResolveTemplateKey(templateRoot, templatePath);
            var engine = RazorEngines.GetOrAdd(templateRoot, root => new RazorLightEngineBuilder()
                .UseFileSystemProject(root)
                .UseMemoryCachingProvider()
                .Build());

            return await engine.CompileRenderAsync(templateKey, model);
        }

        /// <summary>
        /// 解析用于定位 PDF 模板的 Razor 项目根目录。
        /// </summary>
        private string GetTemplateProjectRootPath()
        {
            return TemplateRootCache.GetOrAdd(_appFolders.WebRootPath, webRootPath =>
            {
                var root = Path.GetFullPath(Path.Combine(webRootPath, ".."));
                if (!Directory.Exists(root))
                {
                    throw new AppException($"pdf template root not found: {root}");
                }

                return root;
            });
        }

        /// <summary>
        /// 解析相对于 Razor 项目根目录的模板键。
        /// </summary>
        private string ResolveTemplateKey(string templateRoot, string templatePath)
        {
            if (templatePath.IsNullOrWhiteSpace())
            {
                throw new AppException("template_path is required.");
            }

            return TemplateKeyCache.GetOrAdd($"{templateRoot}|{templatePath}", _ =>
            {
                var normalized = templatePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
                var candidates = new List<string>();

                if (Path.IsPathRooted(templatePath))
                {
                    candidates.Add(templatePath);
                }

                candidates.Add(Path.Combine(templateRoot, normalized));

                // 同时兼容“完整项目相对路径”和“仅 PdfTemplates 相对路径”两种写法。
                var pdfTemplatesIndex = normalized.IndexOf("PdfTemplates", StringComparison.OrdinalIgnoreCase);
                if (pdfTemplatesIndex >= 0)
                {
                    candidates.Add(Path.Combine(templateRoot, normalized.Substring(pdfTemplatesIndex)));
                }
                else
                {
                    candidates.Add(Path.Combine(templateRoot, "PdfTemplates", normalized));
                }

                var fullPath = candidates
                    .Select(Path.GetFullPath)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .FirstOrDefault(File.Exists);

                if (fullPath == null)
                {
                    throw new AppException($"pdf template file not found: {templatePath}.");
                }

                return Path.GetRelativePath(templateRoot, fullPath).Replace('\\', '/');
            });
        }
    }
}
