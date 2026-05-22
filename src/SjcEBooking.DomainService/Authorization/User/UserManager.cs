using Abp.Authorization;
using Abp.Configuration.Startup;
using Abp.Runtime.Caching;
using Dapper;
using SjcEBooking.DomainService.Authorization.User.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Authorization.User
{
    public class UserManager : SjcEBookingDomainServiceBase, IUserManager
    {
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly ICacheManager _cacheManager;
        private readonly IPermissionManager _permissionManager;
        private readonly IRepositoryService _repositoryService;

        public UserManager(ICacheManager cacheManager,
            IPermissionManager permissionManager,
            IRepositoryService repositoryService,
            IAppSqlServerRepository appSqlServerRepository)
        {
            _cacheManager = cacheManager;
            _permissionManager = permissionManager;
            _repositoryService = repositoryService;
            _appSqlServerRepository = appSqlServerRepository;
        }
        public async Task<bool> IsGrantedAsync(long userId, string permissionName)
        {
            return await IsGrantedAsync(userId, _permissionManager.GetPermission(permissionName));
        }

        public async Task<bool> IsGrantedAsync(long userId, Permission permission)
        {
            //Get cached user permissions
            var cacheItem = await GetUserPermissionCacheItemAsync(userId);
            if (cacheItem == null)
            {
                return false;
            }

            //Check for user-specific value
            if (cacheItem.permission_names.Contains(permission.Name))
            {
                return true;
            }

            return false;
        }

        public async Task<UserInformationDto> UserInformation(long userId)
        {
            var cacheItem = await GetUserPermissionCacheItemAsync(userId);
            if (cacheItem == null)
            {
                return null;
            }
            return new UserInformationDto
            {
                user_id = cacheItem.user_id,
                home_branch = cacheItem.home_branch,
                home_company = cacheItem.home_company,
                home_department = cacheItem.home_department,
                company_list = cacheItem.company_list,
            };
        }
        private async Task<UserPermissionCacheItem> GetUserPermissionCacheItemAsync(long userId)
        {
            var cacheKey = userId + "@" + 0;
            return await _cacheManager.GetUserPermissionCache().GetAsync(cacheKey, async () =>
            {
                var user = await _repositoryService.SysUserRepository.FirstOrDefaultAsync(a => a.Id == userId);
                if (user == null)
                {
                    return null;
                }

                var newCacheItem = new UserPermissionCacheItem()
                {
                    user_id = user.Id,
                    home_branch = user.home_branch,
                    home_department = user.home_department,
                };
                var dic_gp = new Dictionary<string, SysGroupPermissionQueryDto>();
                _ = await _appSqlServerRepository.QueryAsync<SysGroupPermissionQueryDto, SysGroupPermissionNameQueryDto, SysGroupPermissionQueryDto>(@"        
select t.pk,
    t.group_pk,
    t.company_pk,
    t.branch_pk, 
    t.dept_pk,
    t.pk as group_permission_pk,
    t4.permission_name
from [dbo].[sys_group_permission] t
    LEFT JOIN [dbo].[sys_company] t1 on t1.pk = t.company_pk
    LEFT JOIN [dbo].[sys_branch] t2 on t2.pk = t.branch_pk
    LEFT JOIN [dbo].[sys_dept] t3 on t3.pk = t.dept_pk
    left join [dbo].[sys_group_permission_name] t4 on t4.group_permission_pk = t.pk
WHERE 1 = 1
    AND t.is_allow = 'Y'
    AND EXISTS (Select 1
    from [dbo].[sys_group_user] gu
        INNER JOIN [dbo].[sys_group] g on g.pk = gu.group_pk
        INNER JOIN [dbo].[sys_user] u on u.pk = gu.user_pk
    where 1 = 1
        and t.group_pk = g.pk
        and u.Id = @user_id) 
", (a, b) =>
                {
                    if (!dic_gp.TryGetValue(a.pk, out var e))
                    {
                        e = a;
                        e.permission_names = new List<string>();
                        dic_gp.Add(e.pk, e);
                    }
                    if (b is not null && !string.IsNullOrWhiteSpace(b.group_permission_pk)
                        && !string.IsNullOrWhiteSpace(b.permission_name))
                    {
                        e.permission_names.Add(b.permission_name);
                    }
                    return e;
                }, new { user_id = user.Id }, splitOn: "group_permission_pk");
                var gp_list = dic_gp.Values.AsList();

                var company_pk_list = gp_list.Where(x => !string.IsNullOrWhiteSpace(x.company_pk) && string.IsNullOrWhiteSpace(x.branch_pk))
                    .Select(x => x.company_pk).Distinct().ToList();
                var branch_pk_list = gp_list.Where(x => !string.IsNullOrWhiteSpace(x.branch_pk))
                    .Select(x => x.branch_pk).Distinct().ToList();
                branch_pk_list.Add(user.home_branch);

                if (company_pk_list.Count() > 0 || branch_pk_list.Count() > 0)
                {
                    var whereIf = string.Empty;
                    var dp = new Dapper.DynamicParameters();
                    var gpppp = new List<string>();
                    if (company_pk_list.Count() > 0)
                    {
                        gpppp.Add(" c.pk in @company_pks ");
                        dp.Add("company_pks", company_pk_list.ToArray());
                    }
                    if (branch_pk_list.Count() > 0)
                    {
                        gpppp.Add(" b.pk in @branch_pks ");
                        dp.Add("branch_pks", branch_pk_list.ToArray());
                    }
                    if (gpppp.Count > 0)
                    {
                        whereIf += $" AND ({string.Join(" or ", gpppp)}) ";
                    }
                    var dic = new Dictionary<string, UserSessionCompanyDto>();
                    _ = await _appSqlServerRepository.QueryAsync<UserSessionCompanyDto, UserSessionBranchDto, UserSessionCompanyDto>(@$"
SELECT 
    c.id AS company_id,
    c.pk AS company_pk,
    c.code company_code,
    c.name company_name,
    b.system_company,
    b.id branch_id,
    b.pk branch_pk,
    b.code branch_code,
    b.branch_name,
    b.internal_code branch_internal_code
from
    [dbo].[sys_company] c
    INNER JOIN [dbo].[sys_branch] b on b.[system_company] = c.code
where c.is_active = 1
    and b.is_active = 1 
    {whereIf}
", (a, b) =>
                    {
                        if (!dic.TryGetValue(a.company_pk, out var e))
                        {
                            e = a;
                            e.branch_list = new List<UserSessionBranchDto>();
                            dic.Add(e.company_pk, e);
                        }
                        if (b is not null && !string.IsNullOrWhiteSpace(b.branch_pk))
                        {
                            e.branch_list.Add(b);
                        }
                        return e;
                    }, dp, splitOn: "system_company");
                    newCacheItem.company_list = dic.Values.AsList();
                }

                foreach (var g in gp_list)
                {
                    foreach (var ppp in g.permission_names)
                    {
                        newCacheItem.permission_names.Add(ppp);
                    }
                }

                return newCacheItem;
            });
        }
    }
}
