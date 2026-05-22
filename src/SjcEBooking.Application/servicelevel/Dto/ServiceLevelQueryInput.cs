using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.ServiceLevel.Dto
{
    public class ServiceLevelQueryInput : PagedAndSortedResultRequestDto
    {
        public List<ServiceLevelQueryInputDto> filters { get; set; } = new List<ServiceLevelQueryInputDto>();
    }

    public class ServiceLevelQueryInputDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }
}
