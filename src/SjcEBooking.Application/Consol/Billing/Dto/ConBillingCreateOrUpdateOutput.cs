using System.Collections.Generic;

namespace SjcEBooking.Application.Consol.Billing.Dto
{
    public class ConChargeChangeLog
    {
        public string Pk { get; set; }
        public string Action { get; set; }
        public List<ConFieldChangeRecord> Changes { get; set; }
    }

    public class ConBillingCreateOrUpdateOutput
    {
        public List<ConChargeChangeLog> ChangeLogs { get; set; }
    }
}
