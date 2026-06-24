#if false
using Shouldly;
using SjcEBooking.Application.Pdf.Shipment;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;
using Xunit;

namespace SjcEBooking.Tests.Pdf
{
    public class AirWaybillPdfTemplateFactory_Tests
    {
        [Fact]
        public void BuildFromEntities_Should_Map_DocData_And_Shipment_Fields()
        {
            var shipment = new SHP_SHIPMENT
            {
                pk = "SHP-001",
                shp_consign_no = "S260000001GF",
                shp_house_bill = "SHP-HB",
                shp_origin = "HOU",
                shp_origin_name = "HOUSTON",
                shp_destination = "PER",
                shp_destination_name = "PERTH",
                shp_inco = "FOB",
                shp_actual_weight = 3960.3m,
                shp_unit_of_weight = "KG",
                shp_actual_chargeable = 3961.0m,
                shp_outer_packs = 6,
                shp_goods_description = "FALLBACK GOODS",
                shp_insurance_value = 123m,
                shp_insurance_currency = "AUD"
            };
            var docData = new JOB_DOC_DATA
            {
                housebill_number = "S9794172601500041",
                masterbill_number = "15798481714",
                shipper_code = "APGIAH",
                shipper_address_desc = "APG 10131 MILLS RD\nHOUSTON TX 77070-4712 US",
                consignee_code = "CHEAUSJFM",
                consignee_address_desc = "CHEVRON AUSTRALIA PTY LTD\nGPO BOX 51580\nPERTH WA 6845 AU",
                np1_address_desc = "CHEVRON AUSTRALIA PTY LTD GPO BOX 51580 PERTH WA 6845 AU",
                iata_code = "02-3 5959/3132",
                account_no = "C00167990",
                origin_code = "IAH",
                origin_name = "HOUSTON",
                destination_name = "PERTH",
                freight_terms = "CP",
                dv_carriage = "NVD",
                dv_customs = "NCV",
                sci = "SCI",
                goods_description = "STAGE 2 & 3 BUCKETS N/M VOL 23.766 M3",
                is_agreed = "Y",
                issue_date = "2026-02-14",
                place_of_issue_name = "TOTTENHAM"
            };
            var routings = new List<ROUTING>
            {
                new ROUTING { routing_leg_order = 1, routing_voyage_flight = "QR8169", routing_carrier = "QR", routing_discharge_port = "DOH", routing_etd = "2026-02-07" },
                new ROUTING { routing_leg_order = 2, routing_voyage_flight = "VA0022", routing_carrier = "VA", routing_discharge_port = "PER", routing_etd = "2026-02-08" }
            };
            var charges = new List<JCH_JOB_CHARGE>
            {
                new JCH_JOB_CHARGE { jch_charge_desc = "SECURITY", jch_sell_currency = "AUD", jch_ts_sell_amt = 20m }
            };

            var dto = AirWaybillPdfTemplateFactory.BuildFromEntities(
                shipment,
                docData,
                routings,
                charges,
                new UserSessionInfoDto { full_name = "CHRIS WONG", branch_name = "MELBOURNE" });

            dto.AwbCode.ShouldBe("157 IAH 98481714");
            dto.AwbPrefix.ShouldBe("157");
            dto.AwbAirportCode.ShouldBe("IAH");
            dto.AwbSerialNumber.ShouldBe("98481714");
            dto.AwbFooterNumber.ShouldBe("157-98481714");
            dto.HawbNo.ShouldBe("HAWB No: S9794172601500041");
            dto.ShipperAccountNumber.ShouldBe("APGIAH");
            dto.ConsigneeAccountNumber.ShouldBe("CHEAUSJFM");
            dto.DepartureAirport.ShouldBe("HOUSTON");
            dto.DestinationAirport.ShouldBe("PERTH");
            dto.ReferenceNumber.ShouldBe("C00167990");
            dto.OptionalShippingInformation.ShouldBe("TERMS: FOB");
            dto.RoutingTo1.ShouldBe("DOH");
            dto.RoutingByFirstCarrier.ShouldBe("QR");
            dto.RoutingTo2.ShouldBe("PER");
            dto.RoutingBy2.ShouldBe("VA");
            dto.RequestedFlightDate1.ShouldBe("QR8169/07");
            dto.RequestedFlightDate2.ShouldBe("VA0022/08");
            dto.Currency.ShouldBe("AUD");
            dto.ChargesCode.ShouldBe("CP");
            dto.WtValPrepaidMark.ShouldBe(string.Empty);
            dto.WtValCollectMark.ShouldBe("X");
            dto.OtherPrepaidMark.ShouldBe("X");
            dto.OtherCollectMark.ShouldBe(string.Empty);
            dto.DeclaredValueCarriage.ShouldBe("NVD");
            dto.DeclaredValueCustoms.ShouldBe("NCV");
            dto.CargoInsuranceAmount.ShouldBe("AUD 123");
            dto.Pieces.ShouldBe("6");
            dto.GrossWeight.ShouldBe("3960.3");
            dto.WeightUnit.ShouldBe("K");
            dto.ChargeableWeight.ShouldBe("3961.0");
            dto.GoodsDescription.ShouldBe("STAGE 2 & 3 BUCKETS\nN/M\nVOL 23.766 M3");
            dto.ShipperSignatureName.ShouldBe("CHRIS WONG");
            dto.ExecutedDate.ShouldBe("14-Feb-26");
            dto.ExecutedPlace.ShouldBe("TOTTENHAM");
            dto.OtherCharges.Count.ShouldBe(1);
            dto.OtherCharges[0].Description.ShouldBe("A SECURITY");
            dto.OtherCharges[0].Amount.ShouldBe("AS AGREED");
        }
    }
}
#endif
