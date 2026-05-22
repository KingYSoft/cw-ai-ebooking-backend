using Abp.Configuration.Startup;
using Abp.Domain.Uow;
using Facade.Dapper.SqlServer;

using SjcEBooking.SqlServer.EntityFrameworkCore;
using System;

namespace SjcEBooking.DomainService.Share
{
    public class MyConnectionStringResolver : DefaultConnectionStringResolver
    {
        private readonly IFacadeConfiguration _facadeConfiguration;

        public MyConnectionStringResolver(IAbpStartupConfiguration configuration, IFacadeConfiguration facadeConfiguration)
            : base(configuration)
        {
            _facadeConfiguration = facadeConfiguration;
        }

        public override string GetNameOrConnectionString(ConnectionStringResolveArgs args)
        {
            if (args["DbContextConcreteType"] as Type == typeof(SjcEBookingSqlServerDbContext))
            {
                return _facadeConfiguration.SqlServerConnString;
            }
            // Fallback to base resolver.
            return base.GetNameOrConnectionString(args);
        }
    }
}
