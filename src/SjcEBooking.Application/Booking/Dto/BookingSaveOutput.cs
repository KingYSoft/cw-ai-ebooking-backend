using Abp.Application.Services.Dto;
using Abp.Domain.Entities;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingSaveOutput : EntityDto<long>
    {
        public string pk { get; set; }
        public string bkg_consign_no { get; set; }
    }
}
