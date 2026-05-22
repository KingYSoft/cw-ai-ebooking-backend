using Castle.Core.Logging;
using Quartz;
using SjcEBooking.DomainService.Schedules;
using System;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Schedules
{
    /// <summary>
    /// demo 定时任务
    /// </summary>
    public class DemoSchedule : ScheduleJobBase, Abp.Dependency.ITransientDependency
    {
        public DemoSchedule()
        {
        }
        public override async Task ExecuteJobAsync(IJobExecutionContext context)
        {
            try
            {
                Logger.Debug("DemoSchedule 执行了");

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Logger.Error("DemoSchedule 执行失败", ex);
            }
        }
    }
}
