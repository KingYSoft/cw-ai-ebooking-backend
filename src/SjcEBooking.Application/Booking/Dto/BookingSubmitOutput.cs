using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Booking.Dto
{
    /// <summary>
    /// Freight eBooking 提交结果。
    /// </summary>
    public class BookingSubmitOutput : EntityDto<long>
    {
        public string pk { get; set; }

        public string bkg_consign_no { get; set; }

        public string bkg_status { get; set; }

        public string active_status { get; set; }

        public bool can_save { get; set; }

        public bool can_submit { get; set; }
    }
}
