namespace SjcEBooking.Application.Billing.Job
{
    public class SendInvoiceEmailJobArgs
    {
        public string invoice_no { get; set; }

        public string ledger_type { get; set; }

        public string branch_pk { get; set; }

        public long? user_id { get; set; }
    }
}
