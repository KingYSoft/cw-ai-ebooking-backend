using Abp.Dependency;
using Abp.EntityFrameworkCore.Configuration;
using Abp.EntityHistory;
using Abp.Modules;
using Abp.Reflection.Extensions;
using SjcEBooking.DomainService.Share;
using SjcEBooking.SqlServer.EntityFrameworkCore;

namespace SjcEBooking.SqlServer
{
    [DependsOn(
           typeof(SjcEBookingDomainServiceShareModule)
           )]
    public class SjcEBookingSqlServerModule : AbpModule
    {
        public SjcEBookingSqlServerModule()
        {
        }
        public override void PreInitialize()
        {
            Configuration.Modules.AbpEfCore().AddDbContext<SjcEBookingSqlServerDbContext>(options =>
            {
                if (options.ExistingConnection != null)
                {
                    SjcEBookingSqlServerDbContextConfigurer.Configure(options.DbContextOptions, options.ExistingConnection);
                }
                else
                {
                    SjcEBookingSqlServerDbContextConfigurer.Configure(options.DbContextOptions, options.ConnectionString);
                }
            });
            IocManager.RegisterIfNot<IEntityHistoryHelper, EntityHistoryHelper>(DependencyLifeStyle.Transient);
            Configuration.EntityHistory.IsEnabled = true;
            Configuration.EntityHistory.IsEnabledForAnonymousUsers = false;
            Configuration.EntityHistory.Selectors.Add(
                new Abp.NamedTypeSelector(
                    "BKG_BOOKING",
                    type => type.Name == "BKG_BOOKING"
                    ));
            Configuration.EntityHistory.Selectors.Add(
                new Abp.NamedTypeSelector(
                    "SHP_SHIPMENT",
                    type => type.Name == "SHP_SHIPMENT"
                    ));
            Configuration.EntityHistory.Selectors.Add(
                new Abp.NamedTypeSelector(
                    "CON_CONSOL",
                    type => type.Name == "CON_CONSOL"
                    ));


        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(SjcEBookingSqlServerModule).GetAssembly());
        }

    }
}
