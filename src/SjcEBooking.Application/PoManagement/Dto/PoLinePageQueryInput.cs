using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.PoManagement.Dto;

public class PoLinePageQueryInput : PagedAndSortedResultRequestDto
{
    /// <summary>
    /// 主表PK
    /// </summary>
    public string po_head_pk { get; set; }
}