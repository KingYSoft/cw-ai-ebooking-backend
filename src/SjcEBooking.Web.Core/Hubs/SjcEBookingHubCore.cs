using Abp.AspNetCore.SignalR.Hubs;
using Abp.RealTime;
using SjcEBooking.DomainService.Share;

namespace SjcEBooking.Web.Core.Hubs
{
    public class SjcEBookingHubCore : AbpCommonHub
    {
        private readonly IOnlineClientManager _onlineClientManager;
        public SjcEBookingHubCore(IOnlineClientManager onlineClientManager, IOnlineClientInfoProvider onlineClientInfoProvider)
            : base(onlineClientManager, onlineClientInfoProvider)
        {
            LocalizationSourceName = SjcEBookingConsts.ConnectionStringName;
            _onlineClientManager = onlineClientManager;
        }
    }
}