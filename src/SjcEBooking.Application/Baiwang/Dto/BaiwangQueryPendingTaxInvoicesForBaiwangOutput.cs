using System.Collections.Generic;

namespace SjcEBooking.Application.Baiwang.Dto
{
    public class BaiwangQueryPendingTaxInvoicesForBaiwangOutput
    {
        public List<PendingTaxInvoiceForBaiwangRow> list { get; set; } = new List<PendingTaxInvoiceForBaiwangRow>();
    }
}