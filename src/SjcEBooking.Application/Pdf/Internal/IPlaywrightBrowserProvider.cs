using Microsoft.Playwright;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 为 PDF 渲染提供共享的 Playwright 浏览器实例。
    /// </summary>
    public interface IPlaywrightBrowserProvider
    {
        /// <summary>
        /// 获取已初始化的浏览器实例。
        /// </summary>
        Task<IBrowser> GetBrowserAsync();
    }
}
