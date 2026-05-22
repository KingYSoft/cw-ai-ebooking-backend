using Abp.RealTime;
using SjcEBooking.DomainService.Schedules;
using SjcEBooking.DomainService.Share;
using Microsoft.AspNetCore.SignalR;
using Quartz;
using System.Threading.Tasks;
using System;
using System.IO;

namespace SjcEBooking.Web.Host.Hubs
{
    public class SignalRUpdateSystemSchedule : ScheduleJobBase, Abp.Dependency.ITransientDependency
    {
        private readonly IOnlineClientManager _onlineClientManager;
        private readonly IHubContext<SjcEBookingHub> _hubContext;
        private readonly IFacadeConfiguration _facadeConfiguration;
        public SignalRUpdateSystemSchedule(IOnlineClientManager onlineClientManager, IHubContext<SjcEBookingHub> hubContext,
            IFacadeConfiguration facadeConfiguration)
        {
            _onlineClientManager = onlineClientManager;
            _hubContext = hubContext;
            _facadeConfiguration = facadeConfiguration;
        }
        public override async Task ExecuteJobAsync(IJobExecutionContext context)
        {
            if (SignalRUpdateSystemScheduleStatus.executing)
            {
                return;
            }
            else
            {
                SignalRUpdateSystemScheduleStatus.executing = true;
                try
                {
                    if (File.Exists(_facadeConfiguration.WebIndexPath))
                    {
                        var times = File.GetLastWriteTimeUtc(_facadeConfiguration.WebIndexPath).ToString("yyyyMMddHHmmss");

                        var all = await _onlineClientManager.GetAllClientsAsync();

                        foreach (var a in all)
                        {
                            var c = _hubContext.Clients.Client(a.ConnectionId);
                            if (c != null)
                            {
                                await c.SendAsync("updateSystem", $"{times}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error(ex.Message, ex);
                }
                finally
                {
                    SignalRUpdateSystemScheduleStatus.executing = false;
                }
            }
        }
    }
    public static class SignalRUpdateSystemScheduleStatus
    {
        /// <summary>
        /// 执行中
        /// </summary>
        public static bool executing { get; set; }
    }
}
