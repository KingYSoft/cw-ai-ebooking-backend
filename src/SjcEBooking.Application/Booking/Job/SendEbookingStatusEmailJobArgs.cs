namespace SjcEBooking.Application.Booking.Job
{
    /// <summary>
    /// eBooking 同步状态通知邮件参数。
    /// </summary>
    public class SendEbookingStatusEmailJobArgs
    {
        /// <summary>
        /// 用户发送邮件时选择的语言；支持 en、zh-Hans、zh-Hant，未知值回退英文。
        /// </summary>
        public string language { get; set; }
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
        public string sj_ref { get; set; }
        public string po_number { get; set; }
        public string port_of_loading { get; set; }
        public string port_of_discharge { get; set; }
        public string cargo_ready_date { get; set; }
        public string container_quantity_and_type { get; set; }
        public string booking_link { get; set; }
    }
}
