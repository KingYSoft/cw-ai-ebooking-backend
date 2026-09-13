using System.Collections.Generic;
using Abp.AutoMapper;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
namespace SjcEBooking.Application.PartyGroup.Dto
{
  ///<summary>业务组基本资料及配置指纹。</summary>
  [AutoMapFrom(typeof(EBOOKING_PARTY_GROUP))]
  public class PartyGroupQueryPageOutput : EbookingPartyGroupDtoOutput
  {
    ///<summary>组内公司数量。</summary>
    public int org_count { get; set; }
    ///<summary>完整关联记录数量。</summary>
    public int link_count { get; set; }
  }
}
