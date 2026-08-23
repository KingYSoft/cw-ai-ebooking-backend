using Abp.Authorization;
using Abp.AutoMapper;
using Abp.Configuration.Startup;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.BlobStoring.Azure;
using Abp.BlobStoring.FileSystem;
using Abp.MailKit;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Threading.BackgroundWorkers;
using Facade.AutoMapper;
using Facade.Quartz;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.DomainService.BackgroundWorkers;
using SjcEBooking.DomainService.Features;
using SjcEBooking.DomainService.Localization;
using SjcEBooking.DomainService.Navigation;
using SjcEBooking.DomainService.SettingDefinitions;
using SjcEBooking.DomainService.Share;
using SjcEBooking.SqlServer;

namespace SjcEBooking.DomainService
{
    [DependsOn(
        typeof(SjcEBookingSqlServerModule),
        typeof(FacadeQuartzModule),
        typeof(FacadeAutoMapperModule),
        typeof(AbpBlobStoringAzureModule),
        typeof(AbpBlobStoringFileSystemModule)
           )]
    public class SjcEBookingDomainServiceModule : AbpModule
    {

        public SjcEBookingDomainServiceModule()
        {
        }
        public override void PreInitialize()
        {
            Configuration.ReplaceService<IConnectionStringResolver, MyConnectionStringResolver>();

            SjcEBookingLocalizationConfigurer.Configure(Configuration.Localization);

            Configuration.Authorization.Providers.Add<MyAuthorizationProvider>();
            Configuration.Navigation.Providers.Add<MyNavigationProvider>();
            Configuration.Features.Providers.Add<MyFeatureProvider>();

            Configuration.Settings.Providers.Add<MyEmailSettingProvider>();
            Configuration.Settings.Providers.Add<MyLocalizationSettingProvider>();

            Configuration.ReplaceService<IMailKitSmtpBuilder, MyMailKitSmtpBuilder>(DependencyLifeStyle.Transient);

            Configuration.Settings.Providers.Add<MyUserSettingProvider>();
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(SjcEBookingDomainServiceModule).GetAssembly();
            IocManager.RegisterAssemblyByConvention(thisAssembly);
            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                //cfg => cfg.AddProfiles(thisAssembly)
                cfg => cfg.AddMaps(thisAssembly)
            );
        }

        public override void PostInitialize()
        {
            if (Configuration.BackgroundJobs.IsJobExecutionEnabled)
            {
                //Worker DI.
                IocManager.Resolve<IBackgroundWorkerManager>().Add(IocManager.Resolve<ClearLoggerWorker>());
            }
        }
    }
}
