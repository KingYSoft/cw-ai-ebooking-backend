using SjcEBooking.Application.WhsOrder;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Share.Po;
using Shouldly;
using System.Linq;
using Xunit;

namespace SjcEBooking.Tests.WhsOrder
{
    public class WhsOrderApplication_QueryPage_Tests
    {
        [Fact]
        public void ApplyWhsOrders_Should_Filter_By_Current_Organization_Active_And_Allowed_Fields()
        {
            var orders = new[]
            {
                new EBOOKING_WHS_ORDER
                {
                    Id = 1,
                    pk = "whs-1",
                    wso_org_header_pk = "org-1",
                    wso_is_cancelled = 0,
                    wso_booking_reference = "REF-001",
                    wso_consign_no = "SJC-001",
                },
                new EBOOKING_WHS_ORDER
                {
                    Id = 2,
                    pk = "whs-2",
                    wso_org_header_pk = "org-2",
                    wso_is_cancelled = 0,
                    wso_booking_reference = "REF-001",
                    wso_consign_no = "SJC-002",
                },
                new EBOOKING_WHS_ORDER
                {
                    Id = 3,
                    pk = "whs-3",
                    wso_org_header_pk = "org-1",
                    wso_is_cancelled = 1,
                    wso_booking_reference = "REF-001",
                    wso_consign_no = "SJC-003",
                },
            }.AsQueryable();

            var result = WhsOrderApplication.ApplyWhsOrders(orders, new WhsOrderQueryPageInput
            {
                filters =
                {
                    new WhsOrderQueryPageInputDto { key = "wso_booking_reference", op = "Contain", val = "REF" },
                    new WhsOrderQueryPageInputDto { key = "wso_org_header_pk", op = "=", val = "org-2" },
                },
            }, "org-1").ToList();

            result.Count.ShouldBe(1);
            result.Single().Id.ShouldBe(1);
        }
    }
}
