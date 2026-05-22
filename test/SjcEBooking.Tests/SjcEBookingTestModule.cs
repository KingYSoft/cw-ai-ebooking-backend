using Abp.AutoMapper;
using Abp.Configuration.Startup;
using Abp.Dependency;
using Abp.Localization;
using Abp.Modules;
using Abp.Net.Mail;
using Abp.Reflection.Extensions;
using Abp.TestBase;
using Castle.Facilities.Logging;
using Facade.NLogger;
using SjcEBooking.Application;
using SjcEBooking.DomainService.Share;
using System;

namespace SjcEBooking.Tests
{
    [DependsOn(
           typeof(AbpTestBaseModule),
           typeof(SjcEBookingApplicationModule)
           )]
    public class SjcEBookingTestModule : AbpModule
    {
        public SjcEBookingTestModule()
        {
        }

        public override void PreInitialize()
        {
            IocManager.IocContainer.AddFacility<LoggingFacility>(f =>
            {
                f.UseFacadeNLog($"{AppDomain.CurrentDomain.BaseDirectory}\\NLog.config");
            });
            IocManager.Register<IFacadeConfiguration, FacadeConfiguration>(Abp.Dependency.DependencyLifeStyle.Singleton);
            var facadeConfiguration = IocManager.Resolve<FacadeConfiguration>();
            facadeConfiguration.AppName = "SjcEBooking_Tests";
            facadeConfiguration.AppRootPath = AppDomain.CurrentDomain.BaseDirectory;
            facadeConfiguration.IsDevelopment = true;
            facadeConfiguration.AppEnvName = "Development";
            facadeConfiguration.SqlServerConnString = Environment.GetEnvironmentVariable("SJC_TEST_CONNECTION_STRING")
                ?? "Server=localhost;Database=DemoDb;Trusted_Connection=True;TrustServerCertificate=True;Pooling=True;Max Pool Size=1024;";

            // Disable static mapper usage since it breaks unit tests (see https://github.com/aspnetboilerplate/aspnetboilerplate/issues/2052)
            // Configuration.Modules.AbpAutoMapper().UseStaticMapper = false;

            Configuration.Auditing.IsEnabled = false;
            Configuration.Auditing.IsEnabledForAnonymousUsers = true;
            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
            Configuration.MultiTenancy.IsEnabled = SjcEBookingConsts.MultiTenancyEnabled;
            Configuration.DefaultNameOrConnectionString = facadeConfiguration.SqlServerConnString;

            Configuration.ReplaceService<IEmailSender, NullEmailSender>(DependencyLifeStyle.Transient);

            // set licence
            Facade.Configuration.FacadeCoreConfigurationExtensions.Facade(Configuration.Modules).Configure(options =>
            {
                options.Licence = string.Empty;
            });
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(SjcEBookingTestModule).GetAssembly();
            IocManager.RegisterAssemblyByConvention(thisAssembly);
            //  ServiceCollectionRegistrar.Register(IocManager);

            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                //cfg => cfg.AddProfiles(thisAssembly)
                cfg => cfg.AddMaps(thisAssembly)
            );
        }
    }
}
