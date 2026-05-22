using System.Collections.Generic;

namespace SjcEBooking.Application.Baiwang.Dto
{
    public class BaiwangQueryPendingTaxInvoicesForBaiwangInput
    {

        public int maxCount { get; set; } = 1000;
        public string jobNumber { get; set; }
    }
}