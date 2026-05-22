using Abp.AspNetCore.SignalR.Hubs;
using Abp.RealTime;
using Facade.Core.Web;
using SjcEBooking.Web.Core.Hubs;
using Microsoft.AspNetCore.SignalR;
using SjcEBooking.Application.EditLock;
using System;
using System.Threading.Tasks;
using SjcEBooking.Application.EditLock.Dto;

namespace SjcEBooking.Web.Host.Hubs
{
    public class SjcEBookingHub : SjcEBookingHubCore
    {
        private readonly IEditLockApplication _editLockApplication;

        public SjcEBookingHub(
            IOnlineClientManager onlineClientManager,
            IOnlineClientInfoProvider onlineClientInfoProvider,
            IEditLockApplication editLockApplication)
            : base(onlineClientManager, onlineClientInfoProvider)
        {
            _editLockApplication = editLockApplication;
        }
        public async Task<JsonResponse> SendMessage(SendMessageRequest req)
        {
            await Clients.All.SendAsync("ReceiveMessage", new SendMessageResponse
            {
                res_msage = req.user + " " + req.message,
            });
            return new JsonResponse();
        }
        public async Task<string> CheckSession(string request)
        {
            await Task.CompletedTask;
            var userId = Context.GetUserIdOrNull();
            return userId.HasValue ? "1" : "0";
        }
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var result = await _editLockApplication.ReleaseCurrentUserLock();
            if (result.Lock != null)
            {
                await Clients.All.SendAsync("editLockChanged", result);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
    public class SendMessageRequest
    {
        public string user { get; set; }
        public string message { get; set; }
    }
    public class SendMessageResponse
    {
        public string res_msage { get; set; }
    }
}
