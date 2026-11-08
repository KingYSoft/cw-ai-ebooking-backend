using System.Collections.Generic;

namespace Sjc.Application.Pdf.Dto
{
    /// <summary>
    /// DI Order - CFS Booking Form PDF output.
    /// </summary>
    public class WhsDiOrderPdfOutput
    {
        public string LogoDataUri { get; set; }

        public string CompanyName { get; set; }
        public string FactoryName { get; set; }
        public string ItemNo { get; set; }
        public string OcNo { get; set; }
        public string RefNo { get; set; }
        public string SjRefNo { get; set; }

        public string ShipperName { get; set; }
        public string ShipperAddress { get; set; }
        public string ShipperEmail { get; set; }
        public string ShipperTel { get; set; }

        public string ConsigneeName { get; set; }
        public string ConsigneeAddress { get; set; }

        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string FactoryAddress { get; set; }

        public string NotifyParty { get; set; }
        public string FreightTerm { get; set; }
        public string Trucker { get; set; }

        public string VesselVoyage { get; set; }
        public string ETD { get; set; }
        public string MattelSONo { get; set; }
        public string PortOfLoading { get; set; }
        public string PortOfDischarge { get; set; }
        public string PlaceOfDelivery { get; set; }

        public List<WhsDiOrderItemOutput> Items { get; set; } = new List<WhsDiOrderItemOutput>();

        public decimal TotalCtns { get; set; }
        public decimal TotalPieces { get; set; }
        public decimal TotalKgs { get; set; }
        public decimal TotalCbm { get; set; }
        public string SwpmText { get; set; }

        public string CfsWarehouseCode { get; set; }
        public string WarehouseAddressVi { get; set; }
        public string WarehouseAddressEn { get; set; }
        public string WarehouseContact { get; set; }
        public string TradingConditions { get; set; }
    }

    public class WhsDiOrderItemOutput
    {
        public string PoNo { get; set; }
        public string StyleNo { get; set; }
        public string SkuNo { get; set; }
        public string InnerPack { get; set; }
        public string MasterPack { get; set; }
        public string GoodsDescription { get; set; }
        public string CountryOfOrigin { get; set; }
        public decimal Cartons { get; set; }
        public string Dimensions { get; set; }
        public string DeliveryDate { get; set; }
        public string Vendor { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public decimal PiecesPerCarton { get; set; }
        public decimal CbmPerCarton { get; set; }
        public decimal TotalPieces { get; set; }
        public decimal TotalCbm { get; set; }
        public decimal KgPerCarton { get; set; }
        public decimal TotalKgs { get; set; }
        public string HarmonizedCode { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string SerialNumber { get; set; }
    }
}
