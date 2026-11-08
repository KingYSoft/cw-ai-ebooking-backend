using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sjc.Application.Pdf.Dto
{
    public class WhsOrderCRPdfOutput
    {
        public string CompanyName { get; set; }
        public string DocumentationNo { get; set; }
        public string CargoReceiptNo { get; set; }
        public string ExportReference { get; set; }

        public WhsOrderCRPartyOutput Shipper { get; set; }
        public WhsOrderCRPartyOutput Consignee { get; set; }
        public WhsOrderCRPartyOutput NotifyParty { get; set; }
        public WhsOrderCRPartyOutput AlsoNotifyParty { get; set; }

        public string OriginOfGoods { get; set; }

        public string VesselVoyage { get; set; }
        public string PreCarriageBy { get; set; }
        public string TypeOfMovement { get; set; }

        public string PlaceOfReceipt { get; set; }
        public string PortOfLoading { get; set; }
        public string DateCargoReceived { get; set; }
        public string DateLadenOnBoard { get; set; }

        public string PortOfDischarge { get; set; }
        public string PlaceOfDelivery { get; set; }
        public string LoadingPierTerminal { get; set; }

        public List<WhsOrderCRContainerOutput> ContainerRows { get; set; }
            = new List<WhsOrderCRContainerOutput>();

        public List<WhsOrderCRItemOutput> CargoRows { get; set; }
            = new List<WhsOrderCRItemOutput>();

        public decimal TotalPackages { get; set; }
        public decimal TotalGrossWeight { get; set; }
        public decimal TotalMeasurement { get; set; }

        public string IssueDate { get; set; }

        public string Origin { get; set; }

        public string ContainerSummary { get; set; }

    }

    public class WhsOrderCRPartyOutput
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Contact { get; set; }
        public string Telephone { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
    }

    public class WhsOrderCRContainerOutput
    {
        public string ContainerNumber { get; set; }
        public string SealNumber { get; set; }
        public string ContainerType { get; set; }
    }

    public class WhsOrderCRItemOutput
    {
        public string Market { get; set; }
        public string PackingListNumber { get; set; }
        public string ItemCode { get; set; }
        public decimal Quantity { get; set; }
        public string Description { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal Measurement { get; set; }
    }

    /// <summary>
    /// 一张 Inbound 收货单。
    /// </summary>
    public class WhsOrderCRInboundOutput
    {
        public string InboundPk { get; set; }

        public string SystemReceiptNumber { get; set; }

        public string CargoReceiptNo { get; set; }

        public string DateCargoReceived { get; set; }

        public string TruckNumber { get; set; }

        public string Factory { get; set; }

        public string AgentCode { get; set; }

        public string Remarks { get; set; }

        public int ItemCount { get; set; }

        public decimal TotalPackages { get; set; }

        public decimal TotalGrossWeight { get; set; }

        public decimal TotalMeasurement { get; set; }
    }

    /// <summary>
    /// 实际收货货物明细。
    /// </summary>
    public class WhsOrderCRCargoRowOutput
    {
        public string InboundPk { get; set; }

        public string CargoReceiptNo { get; set; }

        public string DateCargoReceived { get; set; }

        public string OrderNo { get; set; }

        public string ItemNumber { get; set; }

        public string ItemDescription { get; set; }

        public string Commodity { get; set; }

        public string Destination { get; set; }

        public string PoNumber { get; set; }

        public string CustomsDeclarationNumber { get; set; }

        public string Uom { get; set; }

        /// <summary>
        /// 实际收货箱数。
        /// WHS_INBOUND_ITEM.quantity
        /// </summary>
        public decimal Packages { get; set; }

        /// <summary>
        /// 实际收货件数。
        /// WHS_INBOUND_ITEM.whs_no_of_pieces
        /// </summary>
        public decimal Pieces { get; set; }

        /// <summary>
        /// 实际收货重量。
        /// </summary>
        public decimal GrossWeight { get; set; }

        /// <summary>
        /// 实际收货 CBM。
        /// </summary>
        public decimal Measurement { get; set; }

        public string Remarks { get; set; }

        public string Market { get; set; }

        public string PackingListNumber { get; set; }

        public string ItemCode { get; set; }
    }
}