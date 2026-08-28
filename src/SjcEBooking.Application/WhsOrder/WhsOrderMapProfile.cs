using AutoMapper;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Share.Po;
using static SjcEBooking.Application.WhsOrder.WhsBookingRecognitionResponseHelper;

namespace SjcEBooking.Application.WhsOrder
{
    public class WhsOrderMapProfile : Profile
    {
        public WhsOrderMapProfile()
        {
            CreateMap<WhsOrderSaveInput, EBOOKING_WHS_ORDER>();
            CreateMap<EBOOKING_WHS_ORDER, EbookingWhsOrderDetailOutput>();

            CreateMap<EBOOKING_WHS_ORDER, WhsBookingFileRecognizeParsedOrder>();
            CreateMap<WhsBookingFileRecognizeParsedOrder, EbookingWhsOrderDetailOutput>();
        }
    }
}
