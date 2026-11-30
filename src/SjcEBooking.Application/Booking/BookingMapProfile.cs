using AutoMapper;
using SjcEBooking.Application.Booking.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.Booking
{
    public class BookingMapProfile : Profile
    {
        public BookingMapProfile()
        {
            CreateMap<BookingSaveInput, EBOOKING_BKG_BOOKING>().ReverseMap();
            CreateMap<EBOOKING_BKG_BOOKING, BookingDetailOutput>();
            CreateMap<EBOOKING_BKG_BOOKING, BookingOcrNewBookingOutput>()
                .ForMember(x => x.shipper, opt => opt.Ignore())
                .ForMember(x => x.consignee, opt => opt.Ignore())
                .ForMember(x => x.notify_party, opt => opt.Ignore())
                .ForMember(x => x.pac_list, opt => opt.Ignore());
            CreateMap<PAC_JOB_PACKING, PacJobPackingCreateUpdateDtoInput>();
            CreateMap<ADD_JOB_ADDRESS, AddJobAddressCreateUpdateDtoInput>();
        }
    }
}
