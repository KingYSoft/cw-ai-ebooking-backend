using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sjc.Application.Pdf.Dto
{
    public class WhsOrderSIPdfOutput
    {
        // Header
        public string Country { get; set; } = "VIETNAM";
        public string Date { get; set; }
        public string Attn { get; set; }
        public string BookingNo { get; set; }

        // Bill of Lading
        public string BillOfLadingType { get; set; }

        public bool IsNegotiable { get; set; }
        public bool IsSeaway { get; set; }
        public bool IsWeb { get; set; }

        // Parties
        public WhsOrderSIPartyOutput Shipper { get; set; }
        public WhsOrderSIPartyOutput Consignee { get; set; }
        public WhsOrderSIPartyOutput InformationContact { get; set; }
        public WhsOrderSIPartyOutput NotifyParty { get; set; }
        public WhsOrderSIPartyOutput SecondNotifyParty { get; set; }

        public string InformationRequirement { get; set; }

        // Vessel
        public string FeederName { get; set; }
        public string FeederVoyage { get; set; }

        public string MotherVessel { get; set; }
        public string MotherVoyage { get; set; }

        // Ports
        public string PortOfLoading { get; set; }
        public string PortOfDischarge { get; set; }

        public string PlaceOfReceipt { get; set; }
        public string PlaceOfDelivery { get; set; }

        public string ExportLicenceNo { get; set; }

        // Shipping Marks：订单主表，显示一次
        public string ShippingMarks { get; set; }

        // Goods Description：Item 的 woi_item 去重后换行
        public string GoodsDescription { get; set; }

        // Market Group：订单主表
        public string MarketGroup { get; set; }

        // HS Codes：Item 的 woi_hs_code 去重后换行
        public string HsCodes { get; set; }

        // Container 独立数据
        public List<WhsOrderSIContainerOutput> ContainerRows { get; set; }
            = new List<WhsOrderSIContainerOutput>();

        // Item 独立数据
        public List<WhsOrderSICargoRowOutput> CargoRows { get; set; }
            = new List<WhsOrderSICargoRowOutput>();
        public decimal TotalPackages { get; set; }
        public decimal TotalGrossWeight { get; set; }
        public decimal TotalNetWeight { get; set; }
        public decimal TotalMeasurement { get; set; }

        // Footer
        public string PaymentTerms { get; set; }
        public string PrepaidAt { get; set; }
        public string IssuingLocation { get; set; }
        public string IssuingDate { get; set; }

        public string DraftBillOfLadingDeliver { get; set; }

        public string ReeferTemperature { get; set; }
        public string ReeferHumidity { get; set; }
        public string OtherRequirement { get; set; }
    }

    /// <summary>
    /// 地址信息
    /// </summary>
    public class WhsOrderSIPartyOutput
    {
        public string Name { get; set; }

        public string Address { get; set; }

        public string Contact { get; set; }

        public string Telephone { get; set; }

        public string Mobile { get; set; }

        public string Email { get; set; }

        public string Fax { get; set; }
    }

    /// <summary>
    /// Shipping Instruction 货物明细
    /// </summary>
    public class WhsOrderSICargoRowOutput
    {
        public string PackageKind { get; set; }

        public decimal Packages { get; set; }

        public decimal GrossWeight { get; set; }

        public decimal NetWeight { get; set; }

        public decimal Measurement { get; set; }
    }

    public class WhsOrderSIContainerOutput
    {
        public string ContainerNumber { get; set; }
        public string SealNumber { get; set; }
        public string ContainerSealNo { get; set; }
        public string ContainerType { get; set; }
    }
}
