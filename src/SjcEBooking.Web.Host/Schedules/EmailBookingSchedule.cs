using Abp.Dependency;
using Quartz;
using SjcEBooking.Application.Booking.EmailImport;
using SjcEBooking.DomainService.Schedules;
using System;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Schedules
{
    [DisallowConcurrentExecution]
    public class EmailBookingSchedule : ScheduleJobBase, ITransientDependency
    {
        private readonly EmailBookingImporter importer;

        public EmailBookingSchedule(EmailBookingImporter importer)
        {
            this.importer = importer;
        }

        public override async Task ExecuteJobAsync(IJobExecutionContext context)
        {
            try
            {
                await importer.ImportAsync(context.MergedJobDataMap.GetString("SourceConnectionString"));
            }
            catch (Exception ex)
            {
                Logger.Error("Email booking scheduled import failed.", ex);
            }
        }
    }
}
