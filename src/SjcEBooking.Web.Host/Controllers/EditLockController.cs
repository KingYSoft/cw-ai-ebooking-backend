using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SjcEBooking.Application.EditLock;
using SjcEBooking.Application.EditLock.Dto;
using SjcEBooking.Web.Core.Controllers;
using SjcEBooking.Web.Host.Hubs;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("api/edit-lock")]
    public class EditLockController : SjcEBookingControllerBase
    {
        private readonly IEditLockApplication _editLockApplication;
        private readonly IHubContext<SjcEBookingHub> _hubContext;

        public EditLockController(IEditLockApplication editLockApplication, IHubContext<SjcEBookingHub> hubContext)
        {
            _editLockApplication = editLockApplication;
            _hubContext = hubContext;
        }

        [HttpPost]
        [Route("acquire")]
        public async Task<JsonResponse<EditLockResultDto>> Acquire([Required][FromBody] EditLockAcquireInput input)
        {
            var result = await _editLockApplication.Acquire(input);
            if (!result.Blocked)
            {
                await _hubContext.Clients.All.SendAsync("editLockChanged", result);
            }

            return new JsonResponse<EditLockResultDto>
            {
                Data = result
            };
        }
        [HttpPost]
        [Route("release")]
        public async Task<JsonResponse<EditLockResultDto>> Release([Required][FromBody] EditLockReleaseInput input)
        {
            var result = await _editLockApplication.Release(input);
            if (!result.Blocked)
            {
                await _hubContext.Clients.All.SendAsync("editLockChanged", result);
            }

            return new JsonResponse<EditLockResultDto>
            {
                Data = result
            };
        }

        [HttpPost]
        [Route("release-beacon")]
        public async Task<JsonResponse<EditLockResultDto>> ReleaseBeacon([FromQuery] EditLockReleaseInput input)
        {
            var result = await _editLockApplication.Release(input);
            if (!result.Blocked)
            {
                await _hubContext.Clients.All.SendAsync("editLockChanged", result);
            }

            return new JsonResponse<EditLockResultDto>
            {
                Data = result
            };
        }
    }
}
