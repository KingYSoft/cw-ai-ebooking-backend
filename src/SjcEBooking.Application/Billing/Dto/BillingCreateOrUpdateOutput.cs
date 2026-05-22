using System.Collections.Generic;

namespace SjcEBooking.Application.Billing.Dto;

public class ChargeChangeLog
{
    public string Pk { get; set; }
    public string Action { get; set; }
    public List<FieldChangeRecord> Changes { get; set; }
}

public class BillingCreateOrUpdateOutput
{
    public List<ChargeChangeLog> ChangeLogs { get; set; }
}
