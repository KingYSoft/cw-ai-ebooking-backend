using Abp.Threading.BackgroundWorkers;
using Abp.Threading.Timers;
using SjcEBooking.DomainService.Share;

namespace SjcEBooking.DomainService.BackgroundWorkers
{
    /// <summary>
    /// 后台工人
    /// </summary>
    public abstract class SjcEBookingBackgroundWorkerBase : AsyncPeriodicBackgroundWorkerBase
    {
        protected SjcEBookingBackgroundWorkerBase(AbpAsyncTimer timer)
             : base(timer)
        {
            LocalizationSourceName = SjcEBookingConsts.LocalizationSourceName;

            // Default value: 5000 (5 seconds). 
            Timer.Period = 5000;
        }
    }
}
