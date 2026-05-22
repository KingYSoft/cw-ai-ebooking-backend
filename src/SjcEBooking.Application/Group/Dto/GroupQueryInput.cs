using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Group.Dto
{
    public class GroupQueryInput : PagedAndSortedResultRequestDto
    {
        public List<GroupQueryInputDto> filters { get; set; } = new List<GroupQueryInputDto>();
    }

    public class GroupQueryInputDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }
}
