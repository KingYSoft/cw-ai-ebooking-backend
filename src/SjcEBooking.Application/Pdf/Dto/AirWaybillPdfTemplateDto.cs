using System.Collections.Generic;

namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// Air Waybill PDF 模板渲染模型。
    /// </summary>
    public class AirWaybillPdfTemplateDto
    {
        /// <summary>
        /// 获取或设置 Logo 的 DataUri 内容。
        /// </summary>
        public string LogoDataUri { get; set; }
        public string DocumentTitle { get; set; } = "Air Waybill";
        public string MawbCode { get; set; }
        public string AwbCode { get; set; }
        public string AwbPrefix { get; set; }
        public string AwbAirportCode { get; set; }
        public string AwbSerialNumber { get; set; }
        public string HawbNo { get; set; }
        /// <summary>
        /// 获取或设置发货人描述。
        /// </summary>
        public string ShipperDesc { get; set; }
        public string ShipperAddress { get; set; }
        public string ShipperAccountNumber { get; set; }

        /// <summary>
        /// 获取或设置收货人描述。
        /// </summary>
        public string ConsigneeDesc { get; set; }
        public string ConsigneeAddress { get; set; }
        public string ConsigneeAccountNumber { get; set; }

        /// <summary>
        /// 获取或设置通知方描述。
        /// </summary>
        public string AccountingInformation { get; set; }
        public string IssuingCarrierNameCity { get; set; }
        public string IataCode { get; set; }
        public string DepartureAirport { get; set; }
        public string ReferenceNumber { get; set; }
        public string OptionalShippingInformation { get; set; }
        public string RoutingTo1 { get; set; }
        public string RoutingByFirstCarrier { get; set; }
        public string RoutingTo2 { get; set; }
        public string RoutingBy2 { get; set; }
        public string Currency { get; set; }
        public string ChargesCode { get; set; }
        public string WtValPrepaidMark { get; set; }
        public string WtValCollectMark { get; set; }
        public string OtherPrepaidMark { get; set; }
        public string OtherCollectMark { get; set; }
        public string DeclaredValueCarriage { get; set; }
        public string DeclaredValueCustoms { get; set; }
        public string DestinationAirport { get; set; }
        public string RequestedFlightDate1 { get; set; }
        public string RequestedFlightDate2 { get; set; }
        public string CargoInsuranceAmount { get; set; }
        public string HandlingInformation { get; set; }
        public string ImpCode { get; set; }
        public string SciCode { get; set; }
        public string Pieces { get; set; }
        public string GrossWeight { get; set; }
        public string WeightUnit { get; set; }
        public string RateClass { get; set; }
        public string Commodity { get; set; }
        public string ChargeableWeight { get; set; }
        public string TotalAmount { get; set; }
        public string GoodsDescription { get; set; }
        public string TotalOtherDueAgent { get; set; }
        public string ShipperSignatureName { get; set; }
        public string TotalPrepaid { get; set; }
        public string TotalCollect { get; set; }
        public string ExecutedDate { get; set; }
        public string ExecutedPlace { get; set; }
        public string IssuingCarrierAgent { get; set; }
        public string AwbFooterNumber { get; set; }
        public List<AirWaybillOtherChargeRow> OtherCharges { get; set; } = new List<AirWaybillOtherChargeRow>();
        public int PageCount { get; set; } = 1;

    }

    public class AirWaybillOtherChargeRow
    {
        public string Description { get; set; }
        public string Amount { get; set; }
    }
}
