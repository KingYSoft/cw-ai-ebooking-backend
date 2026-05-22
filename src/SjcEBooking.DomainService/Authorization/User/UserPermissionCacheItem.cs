using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Authorization.User
{
    /// <summary>
    /// Used to cache roles and permissions of a user.
    /// </summary>
    [Serializable]
    public class UserPermissionCacheItem
    {
        public const string CacheStoreName = "SjcEBookingUserPermissions";

        public long user_id { get; set; }
        public string home_company { get; set; }
        public string home_branch { get; set; }
        public string home_department { get; set; }

        public HashSet<string> permission_names { get; set; }

        public List<UserSessionCompanyDto> company_list { get; set; }

        public UserPermissionCacheItem()
        {
            permission_names = new HashSet<string>();
            company_list = new List<UserSessionCompanyDto>();
        }
    }
    [Serializable]
    public class UserSessionCompanyDto
    {
        public long company_id { get; set; }
        public string company_pk { get; set; }
        public string company_code { get; set; }
        public string company_name { get; set; }
        public string company_title
        {
            get
            {
                return $"{company_code} - {company_name}";
            }
        }
        public List<UserSessionBranchDto> branch_list { get; set; } = new List<UserSessionBranchDto>();
    }
    [Serializable]
    public class UserSessionBranchDto
    {
        public long branch_id { get; set; }
        public string branch_pk { get; set; }
        public string branch_code { get; set; }
        public string branch_name { get; set; }
        public string branch_internal_code { get; set; }

        public string branch_title
        {
            get
            {
                return $"{branch_code} - {branch_name}";
            }
        }
    }

    public class SysGroupPermissionQueryDto
    {
        public string pk { get; set; }
        public string group_pk { get; set; }
        public string company_pk { get; set; }
        public string branch_pk { get; set; }
        public string dept_pk { get; set; }
        public List<string> permission_names { get; set; } = new List<string>();
    }
    public class SysGroupPermissionNameQueryDto
    {
        public string group_permission_pk { get; set; }
        public string permission_name { get; set; }
    }
}