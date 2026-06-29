using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.App;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.Application.Health
{
    public class HealthApplication : SjcEBookingApplicationBase, IHealthApplication
    {
        // private readonly IAppOracleRepository _appQueryRepository;
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        // private readonly IAppMySqlRepository _appMySqlRepository;
        private readonly IRepositoryService _repositoryService;
        public HealthApplication(
            // IAppOracleRepository appQueryRepository,
            IAppSqlServerRepository appSqlServerRepository,
            IRepositoryService repositoryService
            // IAppMySqlRepository appMySqlRepository
            )
        {
            // _appQueryRepository = appQueryRepository;
            _appSqlServerRepository = appSqlServerRepository;
            // _appMySqlRepository = appMySqlRepository;
            _repositoryService = repositoryService;
        }

        public async Task<string> Check()
        {
            // oracle sql
            // return await _appQueryRepository.ExecuteScalarAsync<string>("select to_char(sysdate, 'yyyy-mm-dd hh24:mi:ss') from dual");

            // sqlServer sql
            return await _appSqlServerRepository.ExecuteScalarAsync<string>("SELECT CONVERT(varchar(200), GETDATE(),120)");

            // mysql sql
            //return await _appMySqlRepository.ExecuteScalarAsync<string>("SELECT date_format(now(), '%Y-%m-%d %H:%i:%s')");
        }

        public async Task<object> EfCoreLinqJoinQuery()
        {
            // var query =
            //        from shipment in _repositoryService.ShpShipmentRepository.GetAllReadonly()
            //        join job in _repositoryService.JobJobRepository.GetAllReadonly()
            //            on shipment.pk equals job.job_parent_id
            //        join branchItem in _repositoryService.SysBranchRepository.GetAllReadonly()
            //            on job.job_branch equals branchItem.pk into branchJoin
            //        from branch in branchJoin.DefaultIfEmpty()
            //        where shipment.shp_is_cancelled == 0
            //            && job.job_is_active == 1
            //            && job.job_parent_table_code == "SHP"
            //        orderby job.Id descending
            //        select new
            //        {
            //            ShipmentPk = shipment.pk,
            //            ShipmentHouseBill = shipment.shp_house_bill,
            //            JobPk = job.pk,
            //            JobNo = job.job_job_num,
            //            BranchPk = branch == null ? null : branch.pk,
            //            BranchName = branch == null ? null : branch.branch_name
            //        };

            // var items = await query.Take(10).ToListAsync();
            // return items;
            await Task.CompletedTask;
            return null;
        }
    }
}
