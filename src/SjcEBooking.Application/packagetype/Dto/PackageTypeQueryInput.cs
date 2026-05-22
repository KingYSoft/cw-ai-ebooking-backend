using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.PackageType.Dto
{
    public class PackageTypeQueryInput : PagedAndSortedResultRequestDto
    {
        public List<PackageTypeQueryInputDto> filters { get; set; } = new List<PackageTypeQueryInputDto>();
    }

    public class PackageTypeQueryInputDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }
}
