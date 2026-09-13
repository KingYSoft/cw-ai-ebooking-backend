using System.Collections.Generic;
using Abp.AutoMapper;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
namespace SjcEBooking.Application.PartyGroup.Dto
{
    ///<summary>业务组及明确的成员、关系差量，省略的关联不会被删除。</summary>
    [AutoMapTo(typeof(EBOOKING_PARTY_GROUP))]
    public class PartyGroupSaveInput : EbookingPartyGroupCreateUpdateDtoInput
    {
        public List<string> org_header_pks { get; set; } = new();
        public List<EbookingPartyGroupLinkCreateUpdateDtoInput> link_list { get; set; } = new();
    }
}
