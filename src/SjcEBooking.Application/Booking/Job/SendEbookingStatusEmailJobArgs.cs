namespace SjcEBooking.Application.Booking.Job
{
    /// <summary>
    /// eBooking 同步状态通知邮件参数。
    /// </summary>
    public class SendEbookingStatusEmailJobArgs
    {
        public string action { get; set; }
        public string ebooking_no { get; set; }
        public string booking_no { get; set; }
        public string job_no { get; set; }
        public string shipment_no { get; set; }
        public string shipper { get; set; }
        public string consignee { get; set; }
        public string origin { get; set; }
        public string destination { get; set; }
        public string etd { get; set; }
        public string eta { get; set; }
    }
}
