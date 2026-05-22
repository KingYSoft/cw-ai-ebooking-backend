using Abp.AspNetCore.SignalR.Notifications;
using Abp.IO;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Facade.AspNetCore.Configuration;
using Facade.Core.Configuration;
using SjcEBooking.DomainService.Folders;
using SjcEBooking.Web.Core;
using SjcEBooking.Web.Host.Hubs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.IO;
using SjcEBooking.DomainService.Share;
using Abp.Quartz;
using Quartz;
using Abp.Timing;
using System;
using Microsoft.Extensions.Hosting;

namespace SjcEBooking.Web.Host
{
    [DependsOn(
              typeof(SjcEBookingWebCoreModule)
              )]
    public class SjcEBookingWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public SjcEBookingWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.BuildConfiguration(new FacadeConfigurationBuilderOptions()
            {
                UserSecretsAssembly = typeof(SjcEBookingWebHostModule).GetAssembly()
            });
        }
        /// <summary>
        /// 预加载
        /// </summary>
        public override void PreInitialize()
        {
            // set utc
            Clock.Provider = ClockProviders.Utc;

            // set licence
            Facade.Configuration.FacadeCoreConfigurationExtensions.Facade(Configuration.Modules).Configure(options =>
            {
                options.Licence = "fc_vC4Fod/3q1pRA8AJuAKONYC5n0ctI15tOOk6KMMSIet5dr8JWvIZH5hmLhVw1AEg";
            });
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(SjcEBookingWebHostModule).GetAssembly());
            //hub 被继承后，HubconnectionStore 连接数是空
            if (Configuration.Notifications.Notifiers.Contains(typeof(SignalRRealTimeNotifier)))
            {
                Configuration.Notifications.Notifiers.Remove(typeof(SignalRRealTimeNotifier));
            }
            Configuration.Notifications.Notifiers.Add<NewSignalRRealTimeNotifier>();
        }
        public override void PostInitialize()
        {
            StartQuartz();
            SetAppFolders();
        }
        private void StartQuartz()
        {
            var _config = IocManager.Resolve<IFacadeConfiguration>();
            var _job = IocManager.Resolve<IQuartzScheduleJobManager>();

            _job.ScheduleAsync<SignalRUpdateSystemSchedule>(job =>
            {
                job.WithIdentity("SignalRUpdateSystemSchedule").WithDescription("SignalRUpdateSystemScheduleDescription");
            }, trigger =>
            {
                //5秒之后只执行一次
                trigger.WithIdentity("SignalRUpdateSystemScheduleTrigger").WithDescription("SignalRUpdateSystemScheduleTriggerDescription")
                //.WithSimpleSchedule(a => a.WithRepeatCount(1).WithInterval(System.TimeSpan.FromSeconds(1)));
                .WithCronSchedule("0/5 * * * * ? *")
                .StartNow();
            });

            // _job.ScheduleAsync<DemoSchedule>(job =>
            // {
            //     job.WithIdentity("DemoSchedule").WithDescription("DemoScheduleDescription");
            // }, trigger =>
            // {
            //     //5秒之后只执行一次
            //     trigger.WithIdentity("DemoScheduleTrigger").WithDescription("DemoScheduleTriggerDescription")
            //     //.WithSimpleSchedule(a => a.WithRepeatCount(1).WithInterval(System.TimeSpan.FromSeconds(1)));
            //     .WithCronSchedule("0/5 * * * * ? *")
            //     .StartNow();
            // });
        }
        private void SetAppFolders()
        {
            var appFolders = IocManager.Resolve<AppFolders>();


            appFolders.FileUploadFolder = Path.Combine(_env.WebRootPath, "files", "uploads");
            appFolders.TempFileUploadFolder = Path.Combine(_env.WebRootPath, "temps", "uploads");
            appFolders.TempFileDownloadFolder = Path.Combine(_env.WebRootPath, "temps", "downloads");

            appFolders.FilePdfFolder = Path.Combine(_env.WebRootPath, "files", "pdf");
            appFolders.FilePdfUrl = "/files/pdf";
            appFolders.FileEDocFolder = Path.Combine(_env.WebRootPath, "files", "edoc");
            appFolders.FileEDocUrl = "/files/edoc";
            appFolders.WebRootPath = _env.WebRootPath;
            if (_env.IsDevelopment() || _env.EnvironmentName.Equals("Test", StringComparison.OrdinalIgnoreCase))
            {
                appFolders.SunDir = Path.Combine("c:\\", "sun");
            }
            else
            {
                appFolders.SunDir = Path.Combine(_env.WebRootPath, "sun");
            }

            try
            {
                DirectoryHelper.CreateIfNotExists(appFolders.FileUploadFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.TempFileUploadFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.TempFileDownloadFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.FilePdfFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.FileEDocFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.WebRootPath);
            }
            catch { }
        }
    }
}

