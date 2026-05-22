using System.Collections.Generic;

namespace SjcEBooking.Application.Billing.Dto
{
    public class GenerateInvoicePdfInput
    {
        /// <summary>
        /// Invoice number list (ttl_temp_number)
        /// </summary>
        public List<string> invoice_nos { get; set; }
        
        /// <summary>
        /// 账本类型：AR 或 AP
        /// </summary>
        public string ledger_type { get; set; }
    }

    public class GenerateInvoicePdfOutput
    {
        public List<InvoicePdfResult> results { get; set; } = new List<InvoicePdfResult>();
    }

    public class InvoicePdfResult
    {
        public string invoice_no { get; set; }
        public string pdf_path { get; set; }
    }
}
