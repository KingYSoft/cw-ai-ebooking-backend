using System.Collections.Generic;

namespace SjcEBooking.Application.Consol.Billing.Dto
{
    public class ConVoidInvoiceInput
    {
        /// <summary>
        /// 账本类型: AR 或 AP
        /// </summary>
        public string ledger_type { get; set; }

        /// <summary>
        /// AR 传 ttl_temp_number 列表, AP 传 ttl_consolidated_invoice_ref 列表
        /// </summary>
        public List<string> nos { get; set; }
    }
}
