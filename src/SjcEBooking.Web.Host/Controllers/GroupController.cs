using Abp.Application.Services.Dto;
using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.Group;
using SjcEBooking.Application.Group.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("group")]
    public class GroupController : SjcEBookingControllerBase
    {
        private readonly IGroupApplication _groupApplication;

        public GroupController(IGroupApplication groupApplication)
        {
            _groupApplication = groupApplication;
        }

        [HttpGet]
        [Route("query-page")]
        public async Task<JsonResponse<PagedResultDto<EbookingSysGroupDtoOutput>>> QueryPage([FromQuery] GroupQueryInput input)
        {
            var data = await _groupApplication.QueryPage(input);
            return new JsonResponse<PagedResultDto<EbookingSysGroupDtoOutput>>
            {
                Data = data,
            };
        }

        [HttpGet]
        [Route("detail")]
        public async Task<JsonResponse<GroupDetailOutput>> Detail([FromQuery] string pk)
        {
            return new JsonResponse<GroupDetailOutput>
            {
                Data = await _groupApplication.Detail(pk),
            };
        }

        [HttpPost]
        [Route("save")]
        public async Task<JsonResponse<GroupSaveOutput>> Save([FromBody] GroupSaveInput input)
        {
            return new JsonResponse<GroupSaveOutput>
            {
                Data = await _groupApplication.Save(input),
            };
        }

        [HttpGet]
        [Route("all-permission")]
        public async Task<JsonResponse<GroupAllPermissionOutput>> AllPermission()
        {
            return new JsonResponse<GroupAllPermissionOutput>
            {
                Data = await _groupApplication.AllPermission(),
            };
        }
    }
}
