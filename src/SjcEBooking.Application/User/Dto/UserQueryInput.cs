using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.User.Dto
{
    public class UserQueryInput : PagedAndSortedResultRequestDto
    {
        public List<UserQueryInputDto> filters { get; set; } = new List<UserQueryInputDto>();
    }

    public class UserQueryInputDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }
}
