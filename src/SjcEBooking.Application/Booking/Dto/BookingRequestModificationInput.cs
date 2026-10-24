using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingRequestModificationInput : EntityDto<long>
    {
        public string pk { get; set; }
    }
}
