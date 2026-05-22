using Dapper;
using Facade.Dapper;
using Facade.Dapper.Interceptors;
using Facade.Dapper.SqlServer;
using SjcEBooking.DomainService.Share.App;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SjcEBooking.SqlServer.EntityFrameworkCore.Repositories
{
    public class AppSqlServerRepository : SqlServerQueryRepository<SjcEBookingSqlServerDbContext>, IAppSqlServerRepository
    {
        public AppSqlServerRepository(IFacadeConnectionProvider facadeConnectionProvider)
            : base(facadeConnectionProvider)
        {
        }
    }
}
