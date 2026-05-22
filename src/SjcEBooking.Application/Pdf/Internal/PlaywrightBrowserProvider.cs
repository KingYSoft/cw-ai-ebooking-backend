using Abp.Dependency;
using Microsoft.Playwright;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Pdf.Internal
{
    /// <summary>
    /// 延迟初始化并复用单个无头 Chromium 浏览器实例。
    /// </summary>
    public class PlaywrightBrowserProvider : IPlaywrightBrowserProvider, ISingletonDependency
    {
        private readonly SemaphoreSlim _initLock = new SemaphoreSlim(1, 1);
        private IPlaywright _playwright;
        private IBrowser _browser;

        /// <summary>
        /// 返回缓存的浏览器实例；首次请求时才会真正创建。
        /// </summary>
        public async Task<IBrowser> GetBrowserAsync()
        {
            if (_browser != null)
            {
                return _browser;
            }

            await _initLock.WaitAsync();
            try
            {
                // 获取锁后再次检查，确保并发调用场景下仍然复用同一个浏览器实例。
                if (_browser != null)
                {
                    return _browser;
                }

                _playwright ??= await Playwright.CreateAsync();
                _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = true
                });

                return _browser;
            }
            finally
            {
                _initLock.Release();
            }
        }
    }
}
