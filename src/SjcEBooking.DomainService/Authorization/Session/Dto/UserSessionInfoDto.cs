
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
        public long company_id { get; set; }
        public string company_pk { get; set; }
        public string company_code { get; set; }
        public string company_name { get; set; }
        public string home_currency { get; set; }
        public long branch_id { get; set; }
        public string branch_pk { get; set; }
        public string branch_code { get; set; }
        public string branch_name { get; set; }
        /// <summary>
        /// CN, AU
        /// </summary>
        public string branch_country_code { get; set; }
        /// <summary>
        /// GF, GW
        /// </summary>
        public string branch_internal_code { get; set; }
        public long dept_id { get; set; }
        public string dept_pk { get; set; }
        public string dept_code { get; set; }
        public string dept_desc { get; set; }

        /// <summary>
        /// 关联 org_header org_code
        /// </summary>
        public string org_code { get; set; }
        /// <summary>
        /// permission company
        /// </summary>
        public List<UserSessionCompanyDto> company_list { get; set; } = new List<UserSessionCompanyDto>();
        /// <summary>
        /// permission branch
        /// </summary>
        public List<UserSessionBranchDto> branch_list
        {
            get
            {
                if (company_list.Any())
                {
                    return company_list.SelectMany(c => c.branch_list).ToList();
                }
                else
                {
                    return new List<UserSessionBranchDto>();
                }
            }
        }

    }
}