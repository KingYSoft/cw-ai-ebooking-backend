using Abp.Dependency;
using Abp.Extensions;
using SjcEBooking.DomainService.Repositories;
using System;
using System.Collections.Concurrent;
using System.Linq;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 从仓储加载 PDF 模板实体，并缓存解析结果。
    /// </summary>
    public class PdfTemplateResolverService : ITransientDependency
    {
        private static readonly ConcurrentDictionary<string, PdfResolvedTemplateEntity> Cache = new ConcurrentDictionary<string, PdfResolvedTemplateEntity>(StringComparer.OrdinalIgnoreCase);
        private readonly IRepositoryService _repositoryService;

        /// <summary>
        /// 初始化 <see cref="PdfTemplateResolverService"/> 的新实例。
        /// </summary>
        public PdfTemplateResolverService(IRepositoryService repositoryService)
        {
            _repositoryService = repositoryService;
        }

        /// <summary>
        /// 根据输入参数解析最终生效的模板及已发布版本。
        /// </summary>
        public PdfResolvedTemplateEntity Resolve(string templateCode, string branchPk, string versionNo)
        {
            var cacheKey = string.Join("|",
                templateCode?.Trim() ?? string.Empty,
                branchPk?.Trim() ?? string.Empty,
                versionNo?.Trim() ?? string.Empty);

            return Cache.GetOrAdd(cacheKey, _ =>
            {
                var templates = _repositoryService.PdfTemplateRepository.GetAllReadonly()
                    .Where(x => x.is_active == 1 && x.template_code == templateCode)
                    .ToList();

                var templatePks = templates
                    .Select(x => x.pk)
                    .Where(x => !x.IsNullOrWhiteSpace())
                    .Distinct()
                    .ToList();

                var versions = _repositoryService.PdfTemplateVersionRepository.GetAllReadonly()
                    .Where(x => templatePks.Contains(x.template_pk) && x.is_published == "Y")
                    .ToList();

                return PdfTemplateEntityResolver.Resolve(templates, versions, templateCode, branchPk, versionNo);
            });
        }
    }
}
