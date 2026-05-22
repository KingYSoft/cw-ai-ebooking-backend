using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Common.Dto
{
    public class QueryFilterDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
        public string start { get; set; }
        public string end { get; set; }
    }

    public class QueryPageInput : PagedAndSortedResultRequestDto
    {
        public List<QueryFilterDto> filters { get; set; } = new();
    }
}
