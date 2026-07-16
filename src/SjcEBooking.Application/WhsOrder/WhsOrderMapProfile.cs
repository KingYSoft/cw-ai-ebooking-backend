using AutoMapper;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.WhsOrder
{
    public class WhsOrderMapProfile : Profile
    {
        public WhsOrderMapProfile()
        {
            CreateMap<WhsOrderSaveInput, EBOOKING_WHS_ORDER>();
            CreateMap<EBOOKING_WHS_ORDER, WhsOrderDetailOutput>();

            CreateMap<EBOOKING_WHS_ORDER, WhsOrderQueryPageDto>();



            CreateMap<WhsBookingFileRecognizeParsedOrder, WhsOrderDetailOutput>();
        }
    }
}
