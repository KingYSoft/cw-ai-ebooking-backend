using System.Collections.Generic;
using Abp.AutoMapper;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Share.Po;
namespace SjcEBooking.Application.PartyGroup.Dto
{
    ///<summary>业务组基本资料及配置指纹。</summary>
    [AutoMapFrom(typeof(EBOOKING_PARTY_GROUP))]
    public class PartyGroupDetailOutput : EbookingPartyGroupDtoOutput
    {
        public List<UserQueryOrgHeaderDto> org_header_list { get; set; } = new List<UserQueryOrgHeaderDto>();
        public List<PartyGroupDetailGroupLink> link_list { get; set; } = new List<PartyGroupDetailGroupLink>();
    }

    [AutoMapFrom(typeof(EBOOKING_PARTY_GROUP_LINK))]
    public class PartyGroupDetailGroupLink : EbookingPartyGroupLinkDtoOutput
    {
        public string agent_group_name { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string consignee_group_name { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string shipper_group_name { get; set; }
    }
}
