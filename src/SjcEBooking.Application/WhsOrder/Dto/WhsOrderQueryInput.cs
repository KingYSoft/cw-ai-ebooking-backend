using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    public class WhsOrderQueryPageInput : PagedAndSortedResultRequestDto
    {
        public List<WhsOrderQueryPageInputDto> filters { get; set; } = new List<WhsOrderQueryPageInputDto>();
    }

    public class WhsOrderQueryPageInputDto
    {
        public string key { get; set; }

        public string op { get; set; }

        public string val { get; set; }

        public string start { get; set; }

        public string end { get; set; }
    }
}
