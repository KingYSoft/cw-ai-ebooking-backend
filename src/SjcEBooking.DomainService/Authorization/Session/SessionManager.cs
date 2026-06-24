

using Abp.Authorization;
using Abp.Configuration.Startup;
using Abp.Extensions;
using Abp.Runtime.Caching;
using Abp.Runtime.Session;
using Dapper;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Authorization.User;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Authorization.Session
{
    public class SessionManager : SjcEBookingDomainServiceBase, ISessionManager
    {
        private readonly IPrincipalAccessor _principalAccessor;
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly ICacheManager _cacheManager;
        private readonly IUserManager _userManager;
        public SessionManager(IPrincipalAccessor principalAccessor, IAppSqlServerRepository appSqlServerRepository,
            ICacheManager cacheManager, IUserManager userManager)
        {
            _principalAccessor = principalAccessor;
            _appSqlServerRepository = appSqlServerRepository;
            _cacheManager = cacheManager;
            _userManager = userManager;
        }


        public async Task<UserSessionInfoDto> UserSession()
        {
            var user_id = AbpSession.UserId ?? 0;
            if (user_id <= 0)
            {
                return new UserSessionInfoDto();
            }

            var claimsPrincipal = _principalAccessor.Principal;
            var companyClaim = claimsPrincipal?.Claims?.FirstOrDefault(c => c.Type == SjcEBookingClaimTypes.CompanyPK);
            var company_pk = companyClaim?.Value;
            var branchClaim = claimsPrincipal?.Claims?.FirstOrDefault(c => c.Type == SjcEBookingClaimTypes.BranchPK);
            var branch_pk = branchClaim?.Value;
            var deptClaim = claimsPrincipal?.Claims?.FirstOrDefault(c => c.Type == SjcEBookingClaimTypes.DeptPK);
            var dept_pk = deptClaim?.Value;

            var cacheKey = $"{user_id + "@" + SjcEBookingConsts.TenantId}";
            var output = await _cacheManager.GetUserSessionInfoCache().GetAsync(cacheKey, async () =>
             {
                 var dp = new Dapper.DynamicParameters();
                 var sql = @"
SELECT t.*
FROM [dbo].[sys_user] t 
where 1 = 1
    AND t.id = @user_id;
";
                 dp.Add("user_id", user_id);

                 if (!string.IsNullOrWhiteSpace(company_pk))
                 {
                     sql += @"
SELECT t.*
FROM [dbo].[sys_company] t 
where 1 = 1
    AND t.pk = @company_pk;
";
                     dp.Add("company_pk", company_pk);
                 }
                 else
                 {
                     sql += @"
SELECT 0 AS Id;
";
                 }

                 if (!string.IsNullOrWhiteSpace(branch_pk))
                 {
                     sql += @"
SELECT t.*
FROM [dbo].[sys_branch] t 
where 1 = 1
    AND t.pk = @branch_pk;
";
                     dp.Add("branch_pk", branch_pk);
                 }
                 else
                 {
                     sql += @"
SELECT 0 AS Id;
";
                 }
                 if (!string.IsNullOrWhiteSpace(dept_pk))
                 {
                     sql += @"
SELECT t.*
FROM [dbo].[sys_dept] t 
where 1 = 1
    AND t.pk = @dept_pk;
";
                     dp.Add("dept_pk", dept_pk);
                 }
                 else
                 {
                     sql += @"
SELECT 0 AS Id;
";
                 }
                 var user = new SYS_USER();
                 var company = new SYS_COMPANY();
                 var branch = new SYS_BRANCH();
                 var dept = new SYS_DEPT();
                 using (var ggg = await _appSqlServerRepository.QueryMultipleAsync(sql, dp))
                 {
                     user = ggg.ReadFirstOrDefault<SYS_USER>();
                     company = ggg.ReadFirstOrDefault<SYS_COMPANY>();
                     branch = ggg.ReadFirstOrDefault<SYS_BRANCH>();
                     dept = ggg.ReadFirstOrDefault<SYS_DEPT>();
                 }
                 var output = new UserSessionInfoDto();
                 if (user != null && user.Id > 0)
                 {
                     output.user_id = user.Id;
                     output.login_name = user.login_name;
                     output.full_name = user.full_name;
                     output.email_address = user.email_address;
                     output.short_code = user.short_code;
                     output.mobile_phone = user.mobile_phone;
                     output.work_phone = user.work_phone;
                 }
                 if (company != null && company.Id > 0)
                 {
                     output.company_id = company.Id;
                     output.company_pk = company.pk;
                     output.company_code = company.code;
                     output.company_name = company.name;
                     output.home_currency = company.home_currency;
                 }
                 if (branch != null && branch.Id > 0)
                 {
                     output.branch_id = branch.Id;
                     output.branch_pk = branch.pk;
                     output.branch_code = branch.code;
                     output.branch_name = branch.branch_name;
                     output.branch_country_code = branch.country_code;
                     output.branch_internal_code = branch.internal_code;
                     output.org_code = branch.org_code;
                 }
                 if (dept != null && dept.Id > 0)
                 {
                     output.dept_id = dept.Id;
                     output.dept_pk = dept.pk;
                     output.dept_code = dept.code;
                     output.dept_desc = dept.desc;
                 }

                 return output;
             });
            var userInformation = await _userManager.UserInformation(user_id);
            if (userInformation != null)
            {
                output.company_list = userInformation.company_list;
            }

            return output;
        }
    }
}