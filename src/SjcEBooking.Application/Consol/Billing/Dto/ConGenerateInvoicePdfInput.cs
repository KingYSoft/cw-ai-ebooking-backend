using System.Collections.Generic;

namespace SjcEBooking.Application.Consol.Billing.Dto
{
    public class ConGenerateInvoicePdfInput
    {
        /// <summary>
        /// 发票号列表
        /// AR: ttl_temp_number; AP: ttl_consolidated_invoice_ref
        /// </summary>
        public List<string> invoice_nos { get; set; }

        /// <summary>
        /// 账本类型: AR 或 AP
        /// </summary>
        public string ledger_type { get; set; }
    }

    public class ConGenerateInvoicePdfOutput
    {
        public List<ConInvoicePdfResult> results { get; set; } = new List<ConInvoicePdfResult>();
    }

    public class ConInvoicePdfResult
    {
        public string invoice_no { get; set; }
        public string pdf_path { get; set; }
    }
}
