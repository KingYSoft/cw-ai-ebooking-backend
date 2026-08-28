using AutoMapper;
using Shouldly;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.WhsOrder;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Share.Po;
using Xunit;

namespace SjcEBooking.Tests.WhsOrder
{
    public class WhsOrderMapProfile_Tests
    {
        [Fact]
        public void WhsOrderSaveInput_Profile_Should_Map_Main_Order_Fields()
        {
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<WhsOrderMapProfile>()).CreateMapper();

            var entity = mapper.Map<EBOOKING_WHS_ORDER>(new WhsOrderSaveInput
            {
                pk = "whs-pk",
                wso_booking_reference = "REF-001",
                wso_transport_mode = "SEA",
            });

            entity.pk.ShouldBe("whs-pk");
            entity.wso_booking_reference.ShouldBe("REF-001");
            entity.wso_transport_mode.ShouldBe("SEA");
        }

        [Fact]
        public void WhsOrderDetailOutput_Profile_Should_Map_Main_Order_Fields()
        {
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<WhsOrderMapProfile>()).CreateMapper();

            var output = mapper.Map<EbookingWhsOrderDetailOutput>(new EBOOKING_WHS_ORDER
            {
                Id = 10,
                pk = "whs-pk",
                wso_consign_no = "SJC-001",
            });

            output.Id.ShouldBe(10);
            output.pk.ShouldBe("whs-pk");
            output.wso_consign_no.ShouldBe("SJC-001");
            output.item_list.ShouldNotBeNull();
        }
    }
}
