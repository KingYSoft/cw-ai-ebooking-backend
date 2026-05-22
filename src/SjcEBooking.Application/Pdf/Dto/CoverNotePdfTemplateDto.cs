using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Pdf.Dto
{
    public class CoverNotePdfTemplateDto
    {
        public string LogoBase64 { get; set; }
        public string CompanyName { get; set; }
        public string CompanyAddressMultiLine { get; set; }
        public string CompanyAddress1 { get; set; }
        public string CompanyAddress2 { get; set; }
        public string CompanyPhone { get; set; }
        public string Title { get; set; }
        public string ConsolNo { get; set; }
        public string ConReleaseType  { get; set; }
        public string PrintDateText { get; set; }
        public string PrintedBy { get; set; }
        public string Carrier { get; set; }
        public CoverNotePartyDto ExportAgent { get; set; } = new CoverNotePartyDto();
        public CoverNotePartyDto ImportAgent { get; set; } = new CoverNotePartyDto();

        public string TotalOuterPackages { get; set; }
        public string TotalInnerPackages { get; set; }
        public string TotalWeight { get; set; }
        public string TotalVolume { get; set; }
        public string TotalChargeable { get; set; }
        public string VesselVoyageIMOText { get; set; }
        public string VesselVoyageText { get; set; }
        public string OceanBillOfLading { get; set; }
        public string MasterFreight { get; set; }
        public string CarrierBookingReference { get; set; }
        public string AgentsReference { get; set; }

        public string DepartureCtoText { get; set; }
        public string DepartureCtoPhone { get; set; }
        public string DepartureCtoFax { get; set; }
        public string ArrivalCtoText { get; set; }
        public string ArrivalCtoPhone { get; set; }
        public string ArrivalCtoFax { get; set; }
        public string FirstForeignPort { get; set; }
        public string FirstArrivalPort { get; set; }
        public string LastForeignPort { get; set; }

        public List<CoverNoteRoutingRowDto> RoutingRows { get; set; } = new List<CoverNoteRoutingRowDto>();
        public List<CoverNoteContainerRowDto> ContainerRows { get; set; } = new List<CoverNoteContainerRowDto>();
        public List<CoverNoteShipmentRowDto> ShipmentRows { get; set; } = new List<CoverNoteShipmentRowDto>();
    }

    public class CoverNotePartyDto
    {
        public string Name { get; set; }
        public string AddressMultiLine { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
    }

    public class CoverNoteRoutingRowDto
    {
        public string Mode { get; set; }
        public string VesselVoyage { get; set; }
        public string Carrier { get; set; }
        public string LoadPort { get; set; }
        public string DischargePort { get; set; }
        public string Etd { get; set; }
        public string Eta { get; set; }
    }

    public class CoverNoteContainerRowDto
    {
        public string ContainerNo { get; set; }
        public string Type { get; set; }
        public string Mode { get; set; }
        public string SealNo { get; set; }
        public string WeightText { get; set; }
        public string VolumeText { get; set; }
        public string PacksText { get; set; }
    }

    public class CoverNoteShipmentRowDto
    {
        public string Hbl { get; set; }
        public string JobRef { get; set; }
        public string Master { get; set; }
        public string Origin { get; set; }
        public string ServiceLevel { get; set; }
        public string ConsignorText { get; set; }
        public string ConsignorShipperCode { get; set; }
        public string ConsignorOriginCode { get; set; }
        public string ConsignorShipperDesc { get; set; }
        public string DeclaredValueText { get; set; }
        public string Charges { get; set; }
        public string Permit { get; set; }
        public string DestinationFee { get; set; }
        public string ReleaseType { get; set; }
        public string ConsigneeText { get; set; }
        public string ConsigneeCode { get; set; }
        public string ConsigneeDestination { get; set; }
        public string ConsigneeDesc { get; set; }

        public string WeightText { get; set; }
        public string VolumeText { get; set; }
        public string PacksText { get; set; }
        public string GoodsDescription { get; set; }
    }
}
