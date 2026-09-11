using Abp.Runtime.Caching;
using Abp.Web.Models.AbpUserConfiguration;
using Facade.AspNetCore.Mvc.Authorization;
using Facade.Core.Web;
using SjcEBooking.Application.AppCombobox;
using SjcEBooking.Web.Core.Controllers;
using SjcEBooking.Web.Host.Configuration;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SjcEBooking.DomainService.Authorization.Session;
using Abp.Auditing;
using SjcEBooking.Web.Core.Filters;

namespace SjcEBooking.Web.Host.Controllers
{
    /// <summary>
    /// app
    /// </summary>
    [Route("app")]
    public class AppController : SjcEBookingControllerBase
    {

        private readonly IAppComboboxApplication _appComboboxApplication;
        private readonly MyUserConfigurationBuilder _appUserConfigurationBuilder;
        private readonly ICacheManager _cacheManager;
        private readonly ISessionManager _sessionManager;
        public AppController(IAppComboboxApplication appComboboxApplication,
            MyUserConfigurationBuilder appUserConfigurationBuilder, ICacheManager cacheManager, ISessionManager sessionManager)
        {
            _appComboboxApplication = appComboboxApplication;
            _appUserConfigurationBuilder = appUserConfigurationBuilder;
            _cacheManager = cacheManager;
            _sessionManager = sessionManager;
        }

        [Route("all/config")]
        [HttpGet]
        [NoToken]
        [DisableAuditing]
        [Debounce]
        public async Task<JsonResponse<AbpUserConfigurationDto>> AllConfig()
        {
            var user_id = AbpSession.UserId ?? 0;
            var d = await _appUserConfigurationBuilder.GetAll();
            d.Custom.TryAdd("defaultSourceName", LocalizationSourceName);
            var userSession = await _sessionManager.UserSession();
            d.Custom.TryAdd("userSession", userSession);
            var comboboxConfig = await _appComboboxApplication.ComboboxConfig();
            d.Custom.TryAdd("appComboboxConfig", comboboxConfig);
            d.Custom.TryAdd("isAuthenticated", AbpSession.UserId.HasValue ? true : false);
            return new JsonResponse<AbpUserConfigurationDto>()
            {
                Data = d
            };
        }
        [Route("cache/clear")]
        [HttpGet]
        [NoToken]
        public async Task<JsonResponse> CacheClear()
        {
            var aa = _cacheManager.GetAllCaches();
            foreach (var a in aa)
            {
                await a.ClearAsync();
            }
            return new JsonResponse();
        }
    }
}
