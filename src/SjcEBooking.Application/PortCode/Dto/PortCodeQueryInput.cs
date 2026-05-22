using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.PortCode.Dto
{
    public class PortCodeQueryInput : PagedAndSortedResultRequestDto
    {
        public List<PortCodeQueryInputDto> filters { get; set; } = new List<PortCodeQueryInputDto>();
    }

    public class PortCodeQueryInputDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }
}
