using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Facade.Dapper.Configuration;
using SjcEBooking.DomainService;

namespace SjcEBooking.Application
{
    [DependsOn(
        typeof(SjcEBookingDomainServiceModule)
           )]
    public class SjcEBookingApplicationModule : AbpModule
    {

        public SjcEBookingApplicationModule()
        {
        }
        public override void PreInitialize()
        {
            // Configuration.Modules.FacadeDapper().Configure(a =>
            // {
            //     a.IsEnableMiniProfiler = true;
            // });
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(SjcEBookingApplicationModule).GetAssembly();
            IocManager.RegisterAssemblyByConvention(thisAssembly);
            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                cfg => cfg.AddMaps(thisAssembly)
            );
        }

    }
}
