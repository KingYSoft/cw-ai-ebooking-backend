using Abp.Dependency;
using Facade;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 使用 Playwright 将渲染后的 HTML 生成 PDF 文件。
    /// </summary>
    public class PdfGenerator : ITransientDependency
    {
        private const float OperationTimeoutMilliseconds = 30000;
        private readonly IPlaywrightBrowserProvider _browserProvider;

        /// <summary>
        /// 初始化 <see cref="PdfGenerator"/> 的新实例。
        /// </summary>
        public PdfGenerator(IPlaywrightBrowserProvider browserProvider)
        {
            _browserProvider = browserProvider;
        }

        /// <summary>
        /// 将指定的 HTML 渲染为 PDF，并输出到目标路径。
        /// </summary>
        public async Task GenerateAsync(string html, string fullPath)
        {
            try
            {
                var browser = await _browserProvider.GetBrowserAsync();
                var page = await browser.NewPageAsync();
                try
                {
                    await page.SetContentAsync(html, new PageSetContentOptions
                    {
                        WaitUntil = WaitUntilState.Load,
                        Timeout = OperationTimeoutMilliseconds
                    });

                    await page.PdfAsync(new PagePdfOptions
                    {
                        Path = fullPath,
                        Format = "A4",
                        PrintBackground = true,
                        Margin = new Margin
                        {
                            Top = "8mm",
                            Right = "8mm",
                            Bottom = "8mm",
                            Left = "8mm"
                        }
                    });
                }
                finally
                {
                    await page.CloseAsync();
                }
            }
            catch (PlaywrightException ex)
            {
                throw new AppException($"playwright pdf generate failed: {ex.Message}. Run 'playwright install chromium' for the host environment.");
            }
        }
    }
}
