

using System.Collections.Generic;

namespace SjcEBooking.DomainService.Authorization.User.Dto
{
    public class UserInformationDto
    {
        public long user_id { get; set; }

        public string org_header_pk { get; set; }
        public string org_code { get; set; }
        public string org_full_name { get; set; }

        public List<UserSessionCompanyDto> company_list { get; set; } = new List<UserSessionCompanyDto>();
    }
}