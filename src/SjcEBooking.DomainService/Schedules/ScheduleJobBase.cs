using Abp.Quartz;
using Facade.Quartz;
using SjcEBooking.DomainService.Share;

namespace SjcEBooking.DomainService.Schedules
{
    /// <summary>
    /// 任务调度作业
    /// </summary>
    public abstract class ScheduleJobBase : FacadeScheduleJobBase
    {
        protected ScheduleJobBase() : base()
        {
            LocalizationSourceName = SjcEBookingConsts.LocalizationSourceName;
        }
    }
}
