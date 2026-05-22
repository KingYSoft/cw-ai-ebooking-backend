using Facade.AspNetCore.Mvc.Authorization;
using Facade.Core.Web;
using SjcEBooking.Application.Health;
using SjcEBooking.Web.Core.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    /// <summary>
    /// 健康检查
    /// </summary>
    [Route("health")]
    public class HealthController : SjcEBookingControllerBase
    {
        private readonly IHealthApplication _healthApplication;
        public HealthController(IHealthApplication healthApplication)
        {
            _healthApplication = healthApplication;
        }

        [Route("check")]
        [HttpGet]
        [NoToken]
        public async Task<JsonResponse<string>> Check()
        {
            return new JsonResponse<string>(true, L("WelcomeMessage"))
            {
                Data = await _healthApplication.Check()
            };
        }
        [Route("ef-core-linq-join-query")]
        [HttpGet]
        [NoToken]
        public async Task<JsonResponse<object>> EfCoreLinqJoinQuery()
        {
            return new JsonResponse<object>()
            {
                Data = await _healthApplication.EfCoreLinqJoinQuery()
            };
        }
    }
}
