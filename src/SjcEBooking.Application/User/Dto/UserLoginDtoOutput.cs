
using System.Collections.Generic;
using Abp.AutoMapper;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.User.Dto
{
    [AutoMapFrom(typeof(SYS_USER))]
    public class UserLoginDtoOutput : SysUserDtoOutput
    {
        public string home_company_pk { get; set; }

        public string last_login_company_pk { get; set; }

        public string current_login_company_pk
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(last_login_company_pk))
                {
                    return last_login_company_pk;
                }
                return home_company_pk;
            }
        }
        public string current_login_branch_pk
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(last_logon_branch))
                {
                    return last_logon_branch;
                }
                return home_branch;
            }
        }
        public string current_login_dept_pk
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(last_logon_department))
                {
                    return last_logon_department;
                }
                return home_department;
            }
        }
    }

    public readonly record struct CompanyAndBranchRecord(string company_pk, string branch_pk);
}
