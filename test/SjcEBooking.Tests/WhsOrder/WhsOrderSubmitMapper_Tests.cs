using SjcEBooking.Application.WhsOrder;
using SjcEBooking.DomainService.Share.Po;
using Shouldly;
using Xunit;

namespace SjcEBooking.Tests.WhsOrder
{
    public class WhsOrderSubmitMapper_Tests
    {
        [Fact]
        public void CopyOrder_Should_Copy_Ebooking_Order_To_Submitted_Order_And_Preserve_Target_Id()
        {
            var source = new EBOOKING_WHS_ORDER
            {
                Id = 10,
                pk = "ebooking-whs-pk",
                wso_is_cancelled = 0,
                wso_transport_mode = "SEA",
                wso_consign_no = "WHS-001",
                wso_booking_reference = "BR-001",
                wso_goods_description = "Goods",
                wso_actual_weight = 12.5m,
                wso_unit_of_weight = "KG",
                wso_po_number = "PO-001",
                create_user = "creator",
                last_modify_user = "modifier"
            };
            var target = new WHS_ORDER
            {
                Id = 99,
                pk = "ebooking-whs-pk",
                wso_consign_no = "OLD",
                create_user = "original",
                last_modify_user = "original-modifier"
            };

            WhsOrderSubmitMapper.CopyOrder(source, target);

            target.Id.ShouldBe(99);
            target.pk.ShouldBe("ebooking-whs-pk");
            target.wso_consign_no.ShouldBe("WHS-001");
            target.wso_transport_mode.ShouldBe("SEA");
            target.wso_booking_reference.ShouldBe("BR-001");
            target.wso_goods_description.ShouldBe("Goods");
            target.wso_actual_weight.ShouldBe(12.5m);
            target.wso_unit_of_weight.ShouldBe("KG");
            target.wso_po_number.ShouldBe("PO-001");
            target.create_user.ShouldBe("original");
            target.last_modify_user.ShouldBe("original-modifier");
        }

        [Fact]
        public void CopyItem_Should_Create_Submitted_Item_For_Whs_Order()
        {
            var source = new EBOOKING_WHS_ORDER_ITEM
            {
                pk = "ebooking-item-pk",
                woi_parent_id = "ebooking-whs-pk",
                woi_parent_table = "WSO",
                woi_buyer = "Buyer",
                woi_item = "SKU-001",
                woi_desc = "Item desc",
                woi_gross_wt = 22.5m,
                woi_gw_unit = "KG",
                woi_is_dg = 1,
                create_user = "creator"
            };

            var target = WhsOrderSubmitMapper.CopyItem(source, "ebooking-whs-pk");

            target.Id.ShouldBe(0);
            target.pk.ShouldNotBeNullOrWhiteSpace();
            target.pk.ShouldNotBe("ebooking-item-pk");
            target.woi_parent_id.ShouldBe("ebooking-whs-pk");
            target.woi_parent_table.ShouldBe("WHS");
            target.woi_buyer.ShouldBe("Buyer");
            target.woi_item.ShouldBe("SKU-001");
            target.woi_desc.ShouldBe("Item desc");
            target.woi_gross_wt.ShouldBe(22.5m);
            target.woi_gw_unit.ShouldBe("KG");
            target.woi_is_dg.ShouldBe(1);
            target.create_user.ShouldBeNull();
        }

        [Fact]
        public void CopyAddress_Should_Create_Submitted_Address_For_Whs_Table()
        {
            var source = new ADD_JOB_ADDRESS
            {
                Id = 5,
                pk = "source-address-pk",
                add_parent_id = "ebooking-whs-pk",
                add_parent_table_code = "EBOOKING_WHS",
                add_address_type = "SHIPPER",
                add_address_name = "Shipper Ltd",
                add_address1 = "Line 1",
                add_country_code = "cn",
                create_user = "creator",
                last_modify_user = "modifier"
            };

            var target = WhsOrderSubmitMapper.CopyAddress(source, "ebooking-whs-pk");

            target.Id.ShouldBe(0);
            target.pk.ShouldNotBeNullOrWhiteSpace();
            target.pk.ShouldNotBe("source-address-pk");
            target.add_parent_id.ShouldBe("ebooking-whs-pk");
            target.add_parent_table_code.ShouldBe("WHS");
            target.add_address_type.ShouldBe("SHIPPER");
            target.add_address_name.ShouldBe("Shipper Ltd");
            target.add_address1.ShouldBe("Line 1");
            target.add_country_code.ShouldBe("cn");
            target.add_is_active.ShouldBe(1);
            target.create_user.ShouldBeNull();
            target.last_modify_user.ShouldBeNull();
        }
    }
}
