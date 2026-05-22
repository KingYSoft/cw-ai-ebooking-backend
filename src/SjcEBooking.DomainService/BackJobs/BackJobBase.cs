using Abp.BackgroundJobs;
using SjcEBooking.DomainService.Share;

namespace SjcEBooking.DomainService.BackJobs
{
    /// <summary>
    /// 后台工作队列
    /// </summary>
    /// <typeparam name="TArgs"></typeparam>
    public abstract class BackJobBase<TArgs> : AsyncBackgroundJob<TArgs>
    {
        protected BackJobBase()
            : base()
        {
            LocalizationSourceName = SjcEBookingConsts.LocalizationSourceName;
        }
    }
}
