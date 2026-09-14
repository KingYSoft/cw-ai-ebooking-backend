
using Abp.Authorization;
using SjcEBooking.DomainService.Authorization.User;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Authorization.Session.Dto
{
    public class UserSessionInfoCache
    {
        public const string CacheStoreName = "SjcEBookingUserSessionInfo";
    }
    public class UserSessionInfoDto
    {
        public long user_id { get; set; }
        public string login_name { get; set; }
        public string full_name { get; set; }
        public string email_address { get; set; }
        public string short_code { get; set; }
        public string work_phone { get; set; }
        public string mobile_phone { get; set; }


        ///<summary>
        ///关联 org_header org_code
        ///</summary>
        public string org_header_code { get; set; }
        public string org_header_name { get; set; }
        public string org_header_pk { get; set; }
        ///<summary>
        ///AGENT / CONSIGNEE / SHIPPER
        ///</summary>
        public string role_type { get; set; }

    }
}