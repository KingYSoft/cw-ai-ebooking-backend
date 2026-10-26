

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
            var org_header = claimsPrincipal?.Claims?.FirstOrDefault(c => c.Type == SjcEBookingClaimTypes.ORG_HEADER_PK);
            var org_header_pk = org_header?.Value;

            var cacheKey = $"{user_id + "@" + SjcEBookingConsts.TenantId}";
            var output = await _cacheManager.GetUserSessionInfoCache().GetAsync(cacheKey, async () =>
            {
                var dp = new Dapper.DynamicParameters();
                var sql = @"
SELECT t.*
FROM [dbo].[ebooking_sys_user] t
where 1 = 1
    AND t.id = @user_id;
";
                dp.Add("user_id", user_id);

                if (!string.IsNullOrWhiteSpace(org_header_pk))
                {
                    sql += @"
SELECT t.*
FROM [dbo].[org_header] t
where 1 = 1
    AND t.pk = @org_header_pk;
";
                    dp.Add("org_header_pk", org_header_pk);
                }
                else
                {
                    sql += @"
SELECT 0 AS Id;
";
                }

                sql += @"
SELECT DISTINCT pg.role_type, pgo.org_header_pk
FROM [dbo].[ebooking_sys_user] u
INNER JOIN [dbo].[EBOOKING_SYS_USER_PARTY_GROUP] supg
    ON supg.user_pk = u.pk
INNER JOIN [dbo].[EBOOKING_PARTY_GROUP] pg
    ON pg.pk = supg.group_pk
INNER JOIN [dbo].[EBOOKING_PARTY_GROUP_ORG] pgo
    ON pgo.group_pk = pg.pk
WHERE u.id = @user_id
    AND pg.is_active = 1;
";

                var user = new EBOOKING_SYS_USER();
                var org = new ORG_HEADER();
                var partyOrgs = new List<PartyOrgRow>();
                using (var ggg = await _appSqlServerRepository.QueryMultipleAsync(sql, dp))
                {
                    user = ggg.ReadFirstOrDefault<EBOOKING_SYS_USER>();
                    org = ggg.ReadFirstOrDefault<ORG_HEADER>();
                    partyOrgs = ggg.Read<PartyOrgRow>().ToList();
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
                    output.role_type = user.role_type;
                }
                if (org != null && org.Id > 0)
                {
                    output.org_header_pk = org_header_pk;
                    output.org_header_code = org.org_code;
                    output.org_header_name = org.org_full_name;
                }

                output.agent_org_header_pk_list = partyOrgs
                    .Where(x => x.role_type == "AGENT")
                    .Select(x => x.org_header_pk)
                    .Distinct()
                    .ToList();
                output.consignee_org_header_pk_list = partyOrgs
                    .Where(x => x.role_type == "CONSIGNEE")
                    .Select(x => x.org_header_pk)
                    .Distinct()
                    .ToList();
                output.shipper_org_header_pk_list = partyOrgs
                    .Where(x => x.role_type == "SHIPPER")
                    .Select(x => x.org_header_pk)
                    .Distinct()
                    .ToList();

                return output;
            });

            return output;
        }

        private class PartyOrgRow
        {
            public string role_type { get; set; }
            public string org_header_pk { get; set; }
        }
    }
}
