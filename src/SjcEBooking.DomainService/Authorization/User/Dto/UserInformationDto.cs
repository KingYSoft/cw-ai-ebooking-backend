

using System.Collections.Generic;

namespace SjcEBooking.DomainService.Authorization.User.Dto
{
    public class UserInformationDto
    {
        public long user_id { get; set; }
        public string home_company { get; set; }
        public string home_branch { get; set; }
        public string home_department { get; set; }

        public List<UserSessionCompanyDto> company_list { get; set; } = new List<UserSessionCompanyDto>();
    }
}