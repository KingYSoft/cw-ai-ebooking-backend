using SjcEBooking.DomainService.Share.Po;
using System;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 判断现有的 PDF 渲染任务是否可以被复用。
    /// </summary>
    public static class PdfRenderTaskReuseEvaluator
    {
        /// <summary>
        /// 评估现有渲染任务的复用结果。
        /// </summary>
        public static PdfRenderTaskReuseKind Evaluate(
            PDF_RENDER_TASK task,
            bool fileExists,
            DateTime now,
            bool forceRegenerate,
            TimeSpan successReuseWindow)
        {
            if (task == null)
            {
                return PdfRenderTaskReuseKind.None;
            }

            if (forceRegenerate)
            {
                return PdfRenderTaskReuseKind.None;
            }

            if (!string.Equals(task.status, "SUCCESS", StringComparison.OrdinalIgnoreCase))
            {
                return PdfRenderTaskReuseKind.None;
            }

            if (!fileExists || string.IsNullOrWhiteSpace(task.output_relative_path))
            {
                return PdfRenderTaskReuseKind.None;
            }

            var createdAt = task.CreationTime;
            if (createdAt == default)
            {
                return PdfRenderTaskReuseKind.None;
            }

            return now - createdAt <= successReuseWindow
                ? PdfRenderTaskReuseKind.Success
                : PdfRenderTaskReuseKind.None;
        }
    }

    /// <summary>
    /// 表示渲染任务查询后的复用决策结果。
    /// </summary>
    public enum PdfRenderTaskReuseKind
    {
        /// <summary>
        /// 未找到可复用的任务。
        /// </summary>
        None = 0,

        /// <summary>
        /// 存在处理中任务，但当前实现不复用该状态。
        /// </summary>
        Pending = 1,

        /// <summary>
        /// 存在可直接复用的成功任务。
        /// </summary>
        Success = 2
    }
}
