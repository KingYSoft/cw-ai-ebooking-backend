using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Branch.Dto
{
    public class BranchQueryInput : PagedAndSortedResultRequestDto
    {
        public string query { get; set; }
        public List<BranchQueryInputDto> filters { get; set; } = new List<BranchQueryInputDto>();
    }

    public class BranchQueryInputDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }

    public class GetBranchInput()
    {
        public string Pk {  get; set; }
        public string Code { get; set; }
    }
}
