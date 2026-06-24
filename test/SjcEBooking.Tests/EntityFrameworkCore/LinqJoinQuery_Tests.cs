#if false
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Domain.Uow;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using SjcEBooking.DomainService.Repositories;
using Xunit;

namespace SjcEBooking.Tests.EntityFrameworkCore
{
    public class LinqJoinQuery_Tests : SjcEBookingTestBase
    {
        private readonly IRepositoryService _repositoryService;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public LinqJoinQuery_Tests()
        {
            _repositoryService = Resolve<IRepositoryService>();
            _unitOfWorkManager = Resolve<IUnitOfWorkManager>();
        }

        [Fact]
        public async Task GetAll_Should_Support_EfCore_Linq_Join_Query()
        {
            // var connectionString = Environment.GetEnvironmentVariable("SJC_TEST_CONNECTION_STRING");
            // string.IsNullOrWhiteSpace(connectionString).ShouldBeFalse(
            //     "Set SJC_TEST_CONNECTION_STRING to a SQL Server database that contains shipment/job data.");

            List<LinqJoinShipmentResult> querySyntaxItems;
            List<LinqJoinShipmentResult> methodSyntaxItems;
            using (var unitOfWork = _unitOfWorkManager.Begin())
            {
                var querySyntax =
                    from shipment in _repositoryService.ShpShipmentRepository.GetAllReadonly()
                    join job in _repositoryService.JobJobRepository.GetAllReadonly()
                        on shipment.pk equals job.job_parent_id
                    join branchItem in _repositoryService.SysBranchRepository.GetAllReadonly()
                        on job.job_branch equals branchItem.pk into branchJoin
                    from branch in branchJoin.DefaultIfEmpty()
                    where shipment.shp_is_cancelled == 0
                        && job.job_is_active == 1
                        && job.job_parent_table_code == "SHP"
                    orderby job.Id descending
                    select new LinqJoinShipmentResult
                    {
                        ShipmentPk = shipment.pk,
                        ShipmentHouseBill = shipment.shp_house_bill,
                        JobPk = job.pk,
                        JobNo = job.job_job_num,
                        BranchPk = branch == null ? null : branch.pk,
                        BranchName = branch == null ? null : branch.branch_name
                    };

                var methodSyntax = _repositoryService.ShpShipmentRepository.GetAllReadonly()
                    .Join(
                        _repositoryService.JobJobRepository.GetAllReadonly(),
                        shipment => shipment.pk,
                        job => job.job_parent_id,
                        (shipment, job) => new { shipment, job })
                    .GroupJoin(
                        _repositoryService.SysBranchRepository.GetAllReadonly(),
                        shipmentJob => shipmentJob.job.job_branch,
                        branch => branch.pk,
                        (shipmentJob, branches) => new
                        {
                            shipmentJob.shipment,
                            shipmentJob.job,
                            branches
                        })
                    .SelectMany(
                        shipmentJobBranches => shipmentJobBranches.branches.DefaultIfEmpty(),
                        (shipmentJobBranches, branch) => new
                        {
                            shipmentJobBranches.shipment,
                            shipmentJobBranches.job,
                            branch
                        })
                    .Where(item =>
                        item.shipment.shp_is_cancelled == 0
                        && item.job.job_is_active == 1
                        && item.job.job_parent_table_code == "SHP")
                    .OrderByDescending(item => item.job.Id)
                    .Select(item => new LinqJoinShipmentResult
                    {
                        ShipmentPk = item.shipment.pk,
                        ShipmentHouseBill = item.shipment.shp_house_bill,
                        JobPk = item.job.pk,
                        JobNo = item.job.job_job_num,
                        BranchPk = item.branch == null ? null : item.branch.pk,
                        BranchName = item.branch == null ? null : item.branch.branch_name
                    });

                querySyntaxItems = await querySyntax.Take(10).ToListAsync();
                methodSyntaxItems = await methodSyntax.Take(10).ToListAsync();
                await unitOfWork.CompleteAsync();
            }

            querySyntaxItems.ShouldNotBeEmpty();
            querySyntaxItems.ShouldAllBe(item => !string.IsNullOrWhiteSpace(item.ShipmentPk));
            querySyntaxItems.ShouldAllBe(item => !string.IsNullOrWhiteSpace(item.JobPk));

            methodSyntaxItems.ShouldNotBeEmpty();
            methodSyntaxItems.ShouldAllBe(item => !string.IsNullOrWhiteSpace(item.ShipmentPk));
            methodSyntaxItems.ShouldAllBe(item => !string.IsNullOrWhiteSpace(item.JobPk));
        }

        private sealed class LinqJoinShipmentResult
        {
            public string ShipmentPk { get; set; }

            public string ShipmentHouseBill { get; set; }

            public string JobPk { get; set; }

            public string JobNo { get; set; }

            public string BranchPk { get; set; }

            public string BranchName { get; set; }
        }
    }
}
#endif
