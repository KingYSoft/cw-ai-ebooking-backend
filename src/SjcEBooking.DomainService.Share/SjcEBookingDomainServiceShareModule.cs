using System;
using System.Data;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Dapper;
using Facade.Dapper.SqlServer;
using Facade.NLogger;

namespace SjcEBooking.DomainService.Share
{
    [DependsOn(
           typeof(FacadeNLoggerModule),
           //    typeof(FacadeDapperOralceModule),
           typeof(FacadeDapperSqlServerModule)
           //    typeof(FacadeDapperMySqlModule)
           )]
    public class SjcEBookingDomainServiceShareModule : AbpModule
    {

        public SjcEBookingDomainServiceShareModule()
        {
        }
        public override void PreInitialize()
        {
            SqlMapper.AddTypeHandler(new GuidToStringHandler());
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(SjcEBookingDomainServiceShareModule).GetAssembly());
            Configuration.Auditing.Selectors.RemoveByName("Abp.ApplicationServices");
        }

    }

    public class GuidToStringHandler : SqlMapper.TypeHandler<string>
    {
        public override void SetValue(IDbDataParameter parameter, string value)
        {
            parameter.Value = Guid.Parse(value);
        }

        public override string Parse(object value)
        {
            return value.ToString();
        }
    }

}