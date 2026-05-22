
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.User.Dto
{
    public class UserQueryAllOutput
    {
        public List<UserQueryAllDto> list { get; set; } = new List<UserQueryAllDto>();
    }
    public class UserQueryAllDto : EntityDto<long>
    {
        public string pk { get; set; }
        public string full_name { get; set; }
        public string login_name { get; set; }
        public string email_address { get; set; }
    }
}
