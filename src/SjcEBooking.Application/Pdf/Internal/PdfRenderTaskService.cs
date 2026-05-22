using Abp.Dependency;
using Abp.Json;
using Abp.Timing;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 持久化 PDF 渲染任务记录，并评估近期成功结果是否可复用。
    /// </summary>
    public class PdfRenderTaskService : ITransientDependency
    {
        private readonly IRepositoryService _repositoryService;
        private readonly PdfArtifactPathService _artifactPathService;

        /// <summary>
        /// 初始化 <see cref="PdfRenderTaskService"/> 的新实例。
        /// </summary>
        public PdfRenderTaskService(IRepositoryService repositoryService, PdfArtifactPathService artifactPathService)
        {
            _repositoryService = repositoryService;
            _artifactPathService = artifactPathService;
        }

        /// <summary>
        /// 查找同一业务实体、同一模板版本下最近一次可复用的成功渲染任务。
        /// </summary>
        internal PDF_RENDER_TASK FindReusableSuccessTask(
            string businessPk,
            string businessTable,
            string templateCode,
            string templateVersionPk,
            bool forceRegenerate,
            TimeSpan successReuseWindow)
        {
            var successTask = _repositoryService.PdfRenderTaskRepository.GetAllReadonly()
                .Where(x => x.business_pk == businessPk
                    && x.business_table == businessTable
                    && x.template_code == templateCode
                    && x.template_version_pk == templateVersionPk
                    && x.status == "SUCCESS")
                .OrderByDescending(x => x.CreationTime)
                .ThenByDescending(x => x.Id)
                .FirstOrDefault();

            if (successTask == null)
            {
                return null;
            }

            var fullPath = _artifactPathService.BuildFullPdfPath(successTask.output_relative_path);
            var reuseKind = PdfRenderTaskReuseEvaluator.Evaluate(
                successTask,
                !string.IsNullOrWhiteSpace(fullPath) && File.Exists(fullPath),
                Clock.Now,
                forceRegenerate,
                successReuseWindow);

            return reuseKind == PdfRenderTaskReuseKind.Success ? successTask : null;
        }

        /// <summary>
        /// 保存成功的渲染任务记录。
        /// </summary>
        internal async Task<PDF_RENDER_TASK> SaveSuccessAsync(
            string businessTable,
            PdfBusinessIdentity identity,
            PdfResolvedTemplateEntity resolved,
            PdfBusinessRenderData renderData,
            PdfArtifactPathInfo storage,
            int renderMilliseconds)
        {
            var renderTask = CreateBaseTask(businessTable, identity, resolved);
            renderTask.output_file_name = storage.FileName;
            renderTask.output_relative_path = storage.OutputRelativePath;
            renderTask.status = "SUCCESS";
            renderTask.request_json = renderData.ToJsonString();
            renderTask.render_milliseconds = renderMilliseconds;

            await _repositoryService.PdfRenderTaskRepository.InsertAsync(renderTask);
            return renderTask;
        }

        /// <summary>
        /// 保存失败的渲染任务记录。
        /// </summary>
        internal async Task SaveFailureAsync(
            string businessTable,
            PdfBusinessIdentity identity,
            PdfResolvedTemplateEntity resolved,
            int renderMilliseconds,
            Exception exception)
        {
            var renderTask = CreateBaseTask(businessTable, identity, resolved);
            renderTask.status = "FAILED";
            renderTask.error_message = exception?.ToString();
            renderTask.render_milliseconds = renderMilliseconds;

            await _repositoryService.PdfRenderTaskRepository.InsertAsync(renderTask);
        }

        /// <summary>
        /// 创建成功和失败记录共用的基础渲染任务字段。
        /// </summary>
        private static PDF_RENDER_TASK CreateBaseTask(string businessTable, PdfBusinessIdentity identity, PdfResolvedTemplateEntity resolved)
        {
            return new PDF_RENDER_TASK
            {
                pk = Guid.NewGuid().ToString(),
                business_pk = identity.BusinessPk,
                business_table = businessTable,
                template_code = resolved.Template.template_code,
                template_pk = resolved.Template.pk,
                template_version_pk = resolved.Version.pk
            };
        }
    }
}
