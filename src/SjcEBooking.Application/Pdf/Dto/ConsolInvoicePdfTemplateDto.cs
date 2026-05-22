using System;
using System.Collections.Generic;
using System.Linq;

namespace SjcEBooking.Application.Pdf.Dto
{
    public class ConsolInvoicePdfTemplateDto
    {
        public string LogoBase64 { get; set; } = "";

        public string CompanyName { get; set; } = "";
        public string CompanyAddress1 { get; set; } = "";
        public string CompanyAddress2 { get; set; } = "";
        public string CompanyPhone { get; set; } = "";

        public string InvoiceNo { get; set; } = "";
        public int PageNumber { get; set; } = 1;
        public int TotalPages { get; set; } = 1;

        public List<string> BillToLines { get; set; } = new();

        public DateTime InvoiceDate { get; set; }
        public string CustomerId { get; set; } = "";
        public string ConsolNo { get; set; } = "";
        public string RegistrationNo { get; set; } = "";
        public DateTime DueDate { get; set; }
        public string Terms { get; set; } = "";

        public string PrintedBy { get; set; } = "";

        public string ExportAgent { get; set; } = "";
        public string ImportAgent { get; set; } = "";
        public string Carrier { get; set; } = "";
        public string Loading { get; set; } = "";
        public DateTime? Etd { get; set; }
        public string Discharge { get; set; } = "";
        public DateTime? Eta { get; set; }

        public string CarrierReference { get; set; } = "";
        public string ClientReference { get; set; } = "";
        public string Weight { get; set; } = "";
        public string Volume { get; set; } = "";
        public string VesselVoyageImo { get; set; } = "";
        public string Containers { get; set; } = "";

        public List<InvoiceJobChargeDto> Jobs { get; set; } = new();

        public decimal SubTotal { get; set; }
        public decimal Gst { get; set; }
        public decimal TotalUsd { get; set; }
        public decimal BalanceDue { get; set; }

        public BankInfoDto Bank { get; set; } = new();
        public List<string> CompanyAddressLines { get; set; } = new();

        public string PayRef { get; set; } = "";
        public string IssuedBy { get; set; } = "";
    }

    public class InvoiceJobChargeDto
    {
        public string JobNo { get; set; } = "";
        public string Ref { get; set; } = "";
        public string HblNo { get; set; } = "";
        public string ConsignorConsignee { get; set; } = "";

        public string ShipperCode { get; set; } = "";
        public string ShipperName { get; set; } = "";
        public string ConsigneeCode { get; set; } = "";
        public string ConsigneeName { get; set; } = "";

        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public string WeightText { get; set; } = "";
        public string VolumeText { get; set; } = "";

        public List<InvoiceChargeLinesDto> Charges { get; set; } = new();

        public decimal JobTotal => Charges.Sum(x => x.Amount);
    }

    public class InvoiceChargeLinesDto
    {
        public string ChargeCode { get; set; } = "";
        public string Description { get; set; } = "";

        public decimal Qty { get; set; } = 1;
        public string Unit { get; set; } = "";
        public decimal Rate { get; set; }
        public string Currency { get; set; } = "USD";

        public decimal Amount { get; set; }
    }

    public class BankInfoDto
    {
        public string BankName { get; set; } = "";
        public string Swift { get; set; } = "";
        public string Account { get; set; } = "";
        public List<string> BankAddressLines { get; set; } = new();
    }
}