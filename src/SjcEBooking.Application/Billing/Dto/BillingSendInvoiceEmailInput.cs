namespace SjcEBooking.Application.Billing.Dto
{
    public class BillingSendInvoiceEmailInput
    {
        /// <summary>
        /// AR uses ttl_temp_number; AP uses ttl_consolidated_invoice_ref.
        /// </summary>
        public string invoice_no { get; set; }

        /// <summary>
        /// AR or AP.
        /// </summary>
        public string ledger_type { get; set; }
    }
}
