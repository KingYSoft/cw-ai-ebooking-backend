using Abp.Application.Services.Dto;
using SjcEBooking.Application.Common.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.PartyRole.Dto
{
    public class PartyRoleQueryInput : PagedAndSortedResultRequestDto
    {
        public List<QueryFilterDto> filters { get; set; } = new();
    }
}
