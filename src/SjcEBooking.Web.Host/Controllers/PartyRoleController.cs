using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.PartyRole;
using SjcEBooking.Application.PartyRole.Dto;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.Web.Core.Controllers;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("party-role")]
    [AbpMvcAuthorize(PermissionNameConsts.PERMISSION_SYSTEM_PARTY_ROLE)]
    public class PartyRoleController : SjcEBookingControllerBase
    {
        private readonly IPartyRoleApplication _application;

        public PartyRoleController(IPartyRoleApplication application)
        {
            _application = application;
        }

        [HttpGet("query-page")]
        public async Task<JsonResponse<PagedResultDto<PartyRoleQueryOutput>>> QueryPage([FromQuery] PartyRoleQueryInput input)
        {
            return new() { Data = await _application.QueryPage(input) };
        }

        [HttpGet("detail")]
        public async Task<JsonResponse<PartyRoleDetailOutput>> Detail([FromQuery] string pk)
        {
            return new() { Data = await _application.Detail(pk) };
        }

        [HttpPost("save")]
        public async Task<JsonResponse<PartyRoleSaveOutput>> Save([FromBody] PartyRoleSaveInput input)
        {
            return new() { Data = await _application.Save(input) };
        }

        [HttpPost("delete")]
        public async Task<JsonResponse<bool>> Delete([FromBody] PartyRoleDeleteInput input)
        {
            await _application.Delete(input);
            return new() { Data = true };
        }
    }
}
