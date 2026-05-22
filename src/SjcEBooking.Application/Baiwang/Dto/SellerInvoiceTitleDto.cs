using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Baiwang.Dto
{
    public class InvoiceTitleQueryInput
    {
        public long? Id { get; set; }
        public string Pk { get; set; }
        public string ConsolidatedInvoiceRef { get; set; }
        public string JobNumber { get; set; }
        public string Ledger { get; set; }
        public string Type { get; set; }
        public string SubType { get; set; }
        public string Number { get; set; }
    }
    public class SellerInvoiceTitleDto
    {
        public long TransactionHeaderId { get; set; }
        public string SellerCompanyCode { get; set; }
        public string SellerCompanyName { get; set; }
        public string SellerTaxNo { get; set; }
        public string SellerBranchCode { get; set; }
        public string SellerTitleName { get; set; }
        public string SellerAddress { get; set; }
        public string SellerPhone { get; set; }
        public string SellerBankName { get; set; }
        public string SellerBankAccount { get; set; }
    }

    public class BuyerInvoiceTitleDto
    {
        public long TransactionHeaderId { get; set; }
        public string BuyerBillingPartyCode { get; set; }
        public string BuyerCode { get; set; }
        public string BuyerName { get; set; }
        public string BuyerTaxNo { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerContact { get; set; }
        public string BuyerClientNumber { get; set; }
        public string BuyerCurrency { get; set; }
    }

    public class ShipmentInvoiceInfoDto
    {
        public string BillNo { get; set; }

        public string VesselName { get; set; }

        public string VoyageNo { get; set; }

        public string Origin { get; set; }

        public string Destination { get; set; }

        public string TransportMode { get; set; }
    }

    public class InvoicePreviewDto
    {
        public SellerInvoiceTitleDto Seller { get; set; }

        public BuyerInvoiceTitleDto Buyer { get; set; }

        public InvoiceShipmentInfoDto Shipment { get; set; }

        public string Remark { get; set; }
    }
}
