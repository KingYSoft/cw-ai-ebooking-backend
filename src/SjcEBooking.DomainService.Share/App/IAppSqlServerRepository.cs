using Abp.Dependency;
using Facade.Dapper.SqlServer;

namespace SjcEBooking.DomainService.Share.App
{
    public interface IAppSqlServerRepository : ISqlServerQueryRepository, ITransientDependency
    {
    }
}
