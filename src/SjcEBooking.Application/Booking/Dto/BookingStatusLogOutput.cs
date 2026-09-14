using System;

namespace SjcEBooking.Application.Booking.Dto
{
    /// <summary>
    /// eBooking 状态日志项。
    /// </summary>
    public class BookingStatusLogOutput
    {
        public string bkg_consign_no { get; set; }
        public string action { get; set; }
        public string operator_user { get; set; }
        public DateTime? action_time { get; set; }
    }
}
