

using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Abp.Domain.Entities;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.User.Dto
{
  [AutoMapTo(typeof(EBOOKING_SYS_USER))]
  public class UserSaveInput : EbookingSysUserCreateUpdateDtoInput
  {
    ///<summary>AGENT 组；null 保留原绑定，数组替换该类型绑定。</summary>
    public List<string> agent_group_pks { get; set; }
    ///<summary>CONSIGNEE 组；null 保留原绑定，数组替换该类型绑定。</summary>
    public List<string> consignee_group_pks { get; set; }
    ///<summary>SHIPPER 组；null 保留原绑定，数组替换该类型绑定。</summary>
    public List<string> shipper_group_pks { get; set; }
    public string password_hash { get; set; }
    public List<string> warehouse_list { get; set; } = new List<string>();
    public List<string> group_list { get; set; } = new List<string>();
  }
}
