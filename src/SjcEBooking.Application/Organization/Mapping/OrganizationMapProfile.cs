using AutoMapper;
using SjcEBooking.Application.Organization.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.Organization.Mapping
{
    public class OrganizationMapProfile : Profile
    {
        public OrganizationMapProfile()
        {
            CreateMap<ORG_HEADER, OrgQueryDetailOutput>();
            CreateMap<ORG_HEADER, OrgListDtoOutput>();
        }
    }
}
