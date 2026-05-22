using AutoMapper;
using SjcEBooking.Application.Billing.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.Billing
{
    public class TransactionHeaderMapProfile : Profile
    {
        public TransactionHeaderMapProfile()
        {
            CreateMap<TTH_TRANSACTION_HEADER, TransactionHeaderDto>();
        }
    }
}
