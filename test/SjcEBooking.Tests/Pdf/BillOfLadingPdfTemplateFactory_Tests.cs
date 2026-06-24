#if false
using Shouldly;
using SjcEBooking.Application.Pdf.Shipment;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;
using Xunit;

namespace SjcEBooking.Tests.Pdf
{
    public class BillOfLadingPdfTemplateFactory_Tests
    {
        [Fact]
        public void BuildContainerRows_Should_Use_Packing_Details()
        {
            var shipment = new SHP_SHIPMENT
            {
                shp_transport_mode = "SEA",
                shp_packing_mode = "LCL",
                shp_delivery_mode = "CY/CY"
            };

            var packings = new List<PAC_JOB_PACKING>
            {
                new PAC_JOB_PACKING
                {
                    pac_container_num = "cont-001",
                    pac_seal_num = "seal-001",
                    pac_container_type = "40hq",
                    pac_package_count = 10,
                    pac_pack_type = "CTN",
                    pac_actual_volume = 12.5m,
                    pac_actual_volume_uom = "CBM",
                    pac_gross_weight = 100m,
                    pac_weight_unit = "KGS"
                }
            };

            var packUnits = new List<PACKAGE_TYPE>
            {
                new PACKAGE_TYPE
                {
                    code = "CTN",
                    desc = "carton"
                }
            };

            var rows = BillOfLadingPdfTemplateFactory.BuildContainerRows(packings, shipment, packUnits);

            rows.Count.ShouldBe(1);
            rows[0].ContainerNumber.ShouldBe("CONT-001");
            rows[0].SealNumber.ShouldBe("SEAL-001");
            rows[0].Type.ShouldBe("40HQ");
            rows[0].Packages.ShouldBe("10 CARTON(s)");
            rows[0].Mode.ShouldBe("CY/CY");
            rows[0].Volume.ShouldBe("12.5 CBM");
            rows[0].Weight.ShouldBe("100 KGS");
        }
    }
}
#endif
