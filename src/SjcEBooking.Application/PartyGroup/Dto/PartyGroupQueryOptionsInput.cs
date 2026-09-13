using System.Collections.Generic;
using Abp.Application.Services.Dto;
using SjcEBooking.Application.Common.Dto;
namespace SjcEBooking.Application.PartyGroup.Dto
{
  ///<summary>业务组及其关联分页查询；版本可用于防止跨页读取不同配置。</summary>
  public class PartyGroupQueryOptionsInput : PagedAndSortedResultRequestDto
  {
    public string query { get; set; }
    public string role_type { get; set; }
  }
}
