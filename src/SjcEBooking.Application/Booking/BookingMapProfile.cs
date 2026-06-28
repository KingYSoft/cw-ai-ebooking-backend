using AutoMapper;
using SjcEBooking.Application.Booking.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.Booking
{
    public class BookingMapProfile : Profile
    {
        public BookingMapProfile()
        {
            CreateMap<BookingSaveInput, EBOOKING_BKG_BOOKING>();
            CreateMap<EBOOKING_BKG_BOOKING, BookingDetailOutput>();
        }
    }
}
