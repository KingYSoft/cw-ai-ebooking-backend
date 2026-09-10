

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
    public string password_hash { get; set; }
    public List<string> warehouse_list { get; set; } = new List<string>();
    public List<string> group_list { get; set; } = new List<string>();
  }
}
