using System.Collections.Generic;
using SjcEBooking.Application.Common.Dto;

namespace SjcEBooking.Application.Approval.Dto
{
    public class AddReOpenInput
    {
        /// <summary>
        /// shipment pk
        /// </summary>
        public string pk { get; set; }
    }

    public class AddVoidInvoiceInput
    {
        public List<AddVoidInvoiceItem> Items { get; set; }
    }

    public class AddVoidInvoiceItem
    {
        /// <summary>
        /// jchjobcharge pk 
        /// </summary>
        public string pk { get; set; }
    }

    public class ApprovalReOpenInput
    {
        /// <summary>
        /// Approval pk
        /// </summary>
        public string pk { get; set; }
        public string reason { get; set; }
    }

    public class ApprovalVoidInvoiceInput
    {
        public List<ApprovalVoidInvoiceItem> Items { get; set; }
    }

    public class ApprovalVoidInvoiceItem
    {
        /// <summary>
        /// approve pk
        /// </summary>
        public string pk { get; set; }
        public string reason { get; set; }
    }

    public class AddExchangeRateInput
    {
        /// <summary>
        /// exchange rate pk
        /// </summary>
        public string pk { get; set; }
    }

    public class ApprovalExchangeRateInput
    {
        /// <summary>
        /// approve pk
        /// </summary>
        public string pk { get; set; }
        public string reason { get; set; }
    }
}
