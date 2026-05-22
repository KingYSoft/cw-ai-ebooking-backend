using System.Collections.Generic;

namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// Cover Sheet PDF 模板渲染模型。
    /// </summary>
    public class CoverSheetPdfTemplateDto
    {
        public string LogoBase64 {  get; set; }
        public string CompanyName { get; set; }
        public string CompanyAddressMultiLine { get; set; }
        public string CompanyAddress1 { get; set; }
        public string CompanyAddress2 { get; set; }
        public string CompanyPhone { get; set; }
        public string Title { get; set; }
        public string ConsolNo { get; set; }
        public string PrintDateText { get; set; }
        public string PrintedBy { get; set; }

        public CoverSheetPartyDto ExportAgent { get; set; } = new CoverSheetPartyDto();
        public CoverSheetPartyDto ImportAgent { get; set; } = new CoverSheetPartyDto();

        public string TotalOuterPackages { get; set; }
        public string TotalInnerPackages { get; set; }
        public string TotalWeight { get; set; }
        public string TotalVolume { get; set; }
        public string TotalChargeable { get; set; }

        public string VesselVoyageText { get; set; }
        public string OceanBillOfLading { get; set; }
        public string MasterFreight { get; set; }
        public string CarrierBookingReference { get; set; }
        public string AgentReference { get; set; }

        public string DepartureCtoText { get; set; }
        public string DepartureCtoPhone { get; set; }
        public string DepartureCtoFax { get; set; }
        public string ArrivalCtoText { get; set; }
        public string ArrivalCtoPhone { get; set; }
        public string ArrivalCtoFax { get; set; }
        public string FirstForeignPort { get; set; }
        public string FirstArrivalPort { get; set; }
        public string LastForeignPort { get; set; }

        public List<CoverSheetRoutingRowDto> RoutingRows { get; set; } = new List<CoverSheetRoutingRowDto>();
        public List<CoverSheetContainerRowDto> ContainerRows { get; set; } = new List<CoverSheetContainerRowDto>();
        public List<CoverSheetShipmentRowDto> ShipmentRows { get; set; } = new List<CoverSheetShipmentRowDto>();
    }

    public class CoverSheetPartyDto
    {
        public string Name { get; set; }
        public string AddressMultiLine { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
    }

    public class CoverSheetRoutingRowDto
    {
        public string Mode { get; set; }
        public string VesselVoyage { get; set; }
        public string Carrier { get; set; }
        public string LoadPort { get; set; }
        public string DischargePort { get; set; }
        public string Etd { get; set; }
        public string Eta { get; set; }
    }

    public class CoverSheetContainerRowDto
    {
        public string ContainerNo { get; set; }
        public string Type { get; set; }
        public string Mode { get; set; }
        public string SealNo { get; set; }
        public string WeightText { get; set; }
        public string VolumeText { get; set; }
        public string PacksText { get; set; }
    }

    public class CoverSheetShipmentRowDto
    {
        public string Hbl { get; set; }
        public string JobRef { get; set; }
        public string Master { get; set; }
        public string Origin { get; set; }
        public string ServiceLevel { get; set; }
        public string ConsignorText { get; set; }
        public string DeclaredValueText { get; set; }
        public string Charges { get; set; }
        public string Permit { get; set; }
        public string Destination { get; set; }
        public string ReleaseType { get; set; }
        public string ConsigneeText { get; set; }
        public string WeightText { get; set; }
        public string VolumeText { get; set; }
        public string PacksText { get; set; }
        public string GoodsDescription { get; set; }
    }
}