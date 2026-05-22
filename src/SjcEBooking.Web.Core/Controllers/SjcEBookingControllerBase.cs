using Abp.AspNetCore.Mvc.Authorization;
using Abp.AspNetCore.Mvc.Controllers;
using SjcEBooking.DomainService.Share;
using Microsoft.AspNetCore.Mvc;

namespace SjcEBooking.Web.Core.Controllers
{
    [ApiController]
    [AbpMvcAuthorize]
    public abstract class SjcEBookingControllerBase : AbpController
    {
        protected SjcEBookingControllerBase()
        {
            LocalizationSourceName = SjcEBookingConsts.LocalizationSourceName;
        }
    }
}
