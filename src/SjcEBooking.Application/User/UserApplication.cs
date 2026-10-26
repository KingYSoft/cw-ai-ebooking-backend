using Abp.Authorization;
using Abp.Domain.Uow;
using System.Transactions;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.Application.User.helpers;
using Facade;
using Facade.Core.Web;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using Abp.Application.Services.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SjcEBooking.DomainService.Repositories;
using Abp.Timing;
using SjcEBooking.DomainService.Share;
using Dapper;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Authorization.User.Dto;
using SjcEBooking.DomainService.Authorization.User;
using Abp.Runtime.Caching;
using StackExchange.Profiling.Internal;
using Abp.Extensions;
using Abp.Configuration;
using SjcEBooking.Application.Common;
using Abp.Json;
using SjcEBooking.Application.Organization.Cache;

namespace SjcEBooking.Application.User
{
    public class UserApplication : SjcEBookingApplicationBase, IUserApplication
    {
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly IRepositoryService _repositoryService;
        private readonly ISessionManager _sessionManager;
        private readonly IUserManager _userManager;
        private readonly ICacheManager _cacheManager;
        private readonly ISettingManager _settingManager;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        public UserApplication(IAppSqlServerRepository appSqlServerRepository,
                IRepositoryService repositoryService,
                ISessionManager sessionManager,
                IUserManager userManager, ICacheManager cacheManager, ISettingManager settingManager, IUnitOfWorkManager unitOfWorkManager)
        {
            _appSqlServerRepository = appSqlServerRepository;
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
            _userManager = userManager;
            _cacheManager = cacheManager;
            _settingManager = settingManager;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public async Task<UserLoginDtoOutput> Login(UserLoginInput input)
        {
            if (string.IsNullOrWhiteSpace(input.email))
            {
                throw new AppException(L("EmailNotNull"));
            }
            if (string.IsNullOrWhiteSpace(input.password))
            {
                throw new AppException(L("PasswordNotNull"));
            }
            input.email = input.email.Trim();
            input.password = input.password.Trim();


            var u = await _repositoryService.EbookingSysUserRepository.GetAll()
                .Where(a => a.login_name == input.email || a.email_address == input.email)
                .FirstOrDefaultAsync();
            if (u == null)
            {
                throw new AppException(L("AccountNotExists", input.email));
            }
            if (u.password_hash != input.password)
            {
                throw new AppException(L("PasswordError"));
            }
            if (u.is_active == 0)
            {
                throw new AppException(L("AccountDisabled"));
            }
            if (u.can_login != 1)
            {
                throw new AppException(L("AccountDisabled"));
            }
            if (string.IsNullOrWhiteSpace(u.org_header_pk))
            {
                throw new AppException("User Not Found Organization");
            }
            var user = ObjectMapper.Map<UserLoginDtoOutput>(u);

            var ss = await _appSqlServerRepository.QueryFirstOrDefaultAsync<int>(@"
select count(1) from org_header t
 where t.org_is_active =1
 and t.pk  = @org_header_pk
", new { org_header_pk = u.org_header_pk });

            if (ss <= 0)
            {
                throw new AppException("User Not Found Organization");
            }
            CurrentUnitOfWork.Completed += (object sender, EventArgs args) =>
            {
                u.last_logon_date = Clock.Now.ToString("yyyy-MM-dd HH:mm:ss");
                _repositoryService.EbookingSysUserRepository.Update(u);
            };
            return user;
        }
        // public async Task<UserLoginDtoOutput> SwitchBranch(UserSwitchBranchInput input)
        // {
        //     if (string.IsNullOrWhiteSpace(input.company_pk))
        //     {
        //         throw new AppException("select a company");
        //     }
        //     if (string.IsNullOrWhiteSpace(input.branch_pk))
        //     {
        //         throw new AppException("select a branch");
        //     }
        //     var userId = AbpSession.UserId ?? 0;
        //     var u = await _repositoryService.EbookingSysUserRepository.GetAll()
        //        .Where(a => a.Id == userId)
        //        .FirstOrDefaultAsync();
        //     var user = ObjectMapper.Map<UserLoginDtoOutput>(u);

        //     var ss = await _appSqlServerRepository.QueryAsync<CompanyAndBranchRecord>(@"
        // SELECT
        //     c.pk AS company_pk,
        //     b.pk branch_pk
        // from
        //     [dbo].[sys_company] c
        //     INNER JOIN [dbo].[sys_branch] b on b.[system_company] = c.code
        // where c.is_active = 1
        //     and b.is_active = 1
        //     AND b.pk in @pks
        // ", new { pks = new[] { input.branch_pk } });
        //     if (ss.Any())
        //     {
        //         var b = ss.FirstOrDefault(a => a.company_pk == input.company_pk);
        //         if (b != default)
        //         {
        //             user.last_login_company_pk = b.company_pk;
        //         }
        //         else
        //         {
        //             throw new AppException("Company not found.");
        //         }
        //     }
        //     else
        //     {
        //         throw new AppException(L("BranchNotFound"));
        //     }


        //     user.last_login_company_pk = input.company_pk;
        //     user.last_logon_branch = input.branch_pk;
        //     user.last_logon_department = input.dept_pk;

        //     CurrentUnitOfWork.Completed += (sender, args) =>
        //     {
        //         u.last_logon_branch = user.current_login_branch_pk;
        //         u.last_logon_department = user.current_login_dept_pk;
        //         u.last_logon_date = Clock.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //         _sysUserRepository.UpdateAsync(u);
        //     };
        //     return user;
        // }
        public async Task<UserInformationDto> QuerySwitchTbl()
        {
            var user_id = AbpSession.UserId ?? 0;
            return await _userManager.UserInformation(user_id);
        }
        public async Task<UserSessionInfoDto> Session()
        {
            return await _sessionManager.UserSession();
        }

        public async Task<PagedResultDto<EbookingSysUserDtoOutput>> QueryPage(UserQueryInput input)
        {
            input ??= new UserQueryInput();
            var query = _repositoryService.EbookingSysUserRepository.GetAllReadonly();
            query = EbookingSystemQuery.ApplyUsers(query, input);

            var totalCount = await query.CountAsync();
            query = !string.IsNullOrWhiteSpace(input.Sorting) &&
                    input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase)
                ? query.OrderByDescending(x => x.Id)
                : query.OrderBy(x => x.Id);

            var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();
            var dtos = ObjectMapper.Map<List<EbookingSysUserDtoOutput>>(items);
            return new PagedResultDto<EbookingSysUserDtoOutput>(totalCount, dtos);
        }

        public async Task<List<SysDeptDtoOutput>> QueryWarehouseList()
        {
            var items = await _repositoryService.SysDeptRepository.GetAllReadonly()
                .Where(x => x.is_warehouse == 1)
                .OrderBy(x => x.code)
                .ThenBy(x => x.name)
                .ToListAsync();

            return ObjectMapper.Map<List<SysDeptDtoOutput>>(items);
        }
        public async Task<UserQueryOrgHeaderOutput> QueryOrgHeader(UserQueryOrgHeaderInput input)
        {
            input ??= new UserQueryOrgHeaderInput();
            var skipCount = Math.Max(input.SkipCount, 0);
            var maxResultCount = input.MaxResultCount <= 0
                ? 100
                : input.MaxResultCount;
            var cache = _cacheManager.GetUserQueryOrgHeaderOutputCache();
            var cacheKey = input.ToJsonString().ToMd5();
            var output = await cache.GetAsync(cacheKey, async () =>
            {
                var dp = new Dapper.DynamicParameters();
                dp.Add("skipCount", skipCount);
                dp.Add("maxResultCount", maxResultCount);
                var whereIf = string.Empty;
                if (!string.IsNullOrWhiteSpace(input.query))
                {
                    whereIf += " AND (t.org_code LIKE @query OR t.org_full_name LIKE @query) ";
                    dp.Add("query", $"{input.query.Trim()}%");
                }
                if (input.address_type == "SHIPPER")
                {
                    whereIf += " AND t.org_is_consignor = 1 ";
                }
                else if (input.address_type == "CONSIGNEE")
                {
                    whereIf += " AND t.org_is_consignee = 1 ";
                }
                else
                {
                    // ALL
                }
                var sql = @$"
SELECT
    t.id,
    t.pk,
    t.org_full_name,
    t.org_code,
    t.org_is_active
FROM org_header t
WHERE 1 = 1
    AND t.org_is_active = 1
    AND t.org_is_temp_account = 0
    and t.org_is_temp_account_trucking = 0
    and t.org_is_temp_account_warehouse = 0
    {whereIf}
";
                var orderBy = "ORDER BY t.org_code ASC";
                if (!string.IsNullOrWhiteSpace(input.query))
                {
                    orderBy = @"ORDER BY (CASE WHEN t.org_code = @queryCode THEN 1 ELSE 0 END) DESC, t.org_code ASC";
                    dp.Add("queryCode", input.query);
                }
                var totalSql = @$"
SELECT COUNT(1)
FROM org_header t
WHERE 1 = 1
    AND t.org_is_active = 1
    AND t.org_is_temp_account = 0
    and t.org_is_temp_account_trucking = 0
    and t.org_is_temp_account_warehouse = 0
    {whereIf}
";
                var pageSql = @$"
{sql}
{orderBy}
OFFSET @skipCount ROWS FETCH NEXT @maxResultCount ROWS ONLY
";
                var total = 0;
                var list = new List<UserQueryOrgHeaderDto>();
                using (var multi = await _appSqlServerRepository.QueryMultipleAsync($@"
{totalSql};
{pageSql}
", dp))
                {
                    var _total = await multi.ReadFirstAsync<int>();
                    var _list = await multi.ReadAsync<UserQueryOrgHeaderDto>();

                    total = _total;
                    list = _list.AsList();
                }

                return new UserQueryOrgHeaderOutput()
                {
                    Items = list,
                    TotalCount = total
                };
            });
            if (output.Items.Count == 0)
            {
                cache.Remove(cacheKey);
            }
            return output;
        }
        //         public async Task<string> GetHomeCurrency()
        //         {
        //             var userSession = await _sessionManager.UserSession();
        //             //测试
        //             //userSession.branch_pk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";

        //             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
        //             {
        //                 throw new AppException(L("UserBranchNotFound"));
        //             }

        //             var currency = await _appSqlServerRepository.QueryFirstOrDefaultAsync<string>(@"
        // SELECT c.home_currency
        // FROM [dbo].[sys_branch] b
        // INNER JOIN [dbo].[sys_company] c ON b.[system_company] = c.code
        // WHERE b.pk = @branch_pk
        //     AND b.is_active = 1
        //     AND c.is_active = 1
        // ", new { branch_pk = userSession.branch_pk });

        //             if (string.IsNullOrWhiteSpace(currency))
        //             {
        //                 throw new AppException("Home currency not found");
        //             }

        //             return currency;
        //         }

        //         public async Task<PagedResultDto<SysUserDtoOutput>> QueryPage(UserQueryInput input)
        //         {
        //             input ??= new UserQueryInput();
        //             var query = _sysUserRepository.GetAll().Where(x => x.is_active == 1);
        //             if (input.filters != null && input.filters.Count > 0)
        //             {
        //                 foreach (var f in input.filters)
        //                 {
        //                     if (string.IsNullOrWhiteSpace(f.val))
        //                         continue;

        //                     if (f.key == "id")
        //                     {
        //                         if (!long.TryParse(f.val, out var id))
        //                         {
        //                             throw new AppException("input parmas incorrect.");
        //                         }
        //                         query = query.Where(x => x.Id == id);
        //                     }
        //                     if (f.key == "pk")
        //                     {
        //                         query = query.Where(x => x.pk == f.val);
        //                     }
        //                     if (f.key == "login_name")
        //                     {
        //                         if (f.op == "Equal")
        //                             query = query.Where(x => x.login_name == f.val);
        //                         else if (f.op == "Not Equal")
        //                             query = query.Where(x => x.login_name != f.val);
        //                         else if (f.op == "Contain")
        //                             query = query.Where(x => x.login_name.Contains(f.val));
        //                         else if (f.op == "Not Contain")
        //                             query = query.Where(x => !x.login_name.Contains(f.val));
        //                     }
        //                     if (f.key == "full_name")
        //                     {
        //                         if (f.op == "Equal")
        //                             query = query.Where(x => x.full_name == f.val);
        //                         else if (f.op == "Not Equal")
        //                             query = query.Where(x => x.full_name != f.val);
        //                         else if (f.op == "Contain")
        //                             query = query.Where(x => x.full_name.Contains(f.val));
        //                         else if (f.op == "Not Contain")
        //                             query = query.Where(x => !x.full_name.Contains(f.val));
        //                     }
        //                     if (f.key == "email_address")
        //                     {
        //                         if (f.op == "Equal")
        //                             query = query.Where(x => x.email_address == f.val);
        //                         else if (f.op == "Not Equal")
        //                             query = query.Where(x => x.email_address != f.val);
        //                         else if (f.op == "Contain")
        //                             query = query.Where(x => x.email_address.Contains(f.val));
        //                         else if (f.op == "Not Contain")
        //                             query = query.Where(x => !x.email_address.Contains(f.val));
        //                     }
        //                     if (f.key == "mobile_phone")
        //                     {
        //                         if (f.op == "Equal")
        //                             query = query.Where(x => x.mobile_phone == f.val);
        //                         else if (f.op == "Not Equal")
        //                             query = query.Where(x => x.mobile_phone != f.val);
        //                         else if (f.op == "Contain")
        //                             query = query.Where(x => x.mobile_phone.Contains(f.val));
        //                         else if (f.op == "Not Contain")
        //                             query = query.Where(x => !x.mobile_phone.Contains(f.val));
        //                     }
        //                 }
        //             }

        //             var totalCount = await query.CountAsync();

        //             if (!string.IsNullOrWhiteSpace(input.Sorting) && input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
        //             {
        //                 query = query.OrderByDescending(x => x.Id);
        //             }
        //             else
        //             {
        //                 query = query.OrderBy(x => x.Id);
        //             }

        //             var items = query
        //                 .Skip(input.SkipCount)
        //                 .Take(input.MaxResultCount)
        //                 .ToList();

        //             var dtos = items.Select(x => ObjectMapper.Map<SysUserDtoOutput>(x)).ToList();

        //             return new PagedResultDto<SysUserDtoOutput>
        //             {
        //                 TotalCount = totalCount,
        //                 Items = dtos
        //             };
        //         }

        //         public async Task<SysUserDtoOutput> Save(SysUserCreateUpdateDtoInput input)
        //         {
        //             if (input.Id > 0)
        //             {
        //                 // update entity
        //                 var entity = await _sysUserRepository.GetAllReadonly()
        //                     .Where(x => x.Id == input.Id && x.is_active == 1)
        //                     .FirstOrDefaultAsync();
        //                 if (entity == null)
        //                     throw new AppException(L("RecordNotFound"));

        //                 entity.login_name = input.login_name;
        //                 entity.full_name = input.full_name;
        //                 entity.email_address = input.email_address;
        //                 entity.mobile_phone = input.mobile_phone;
        //                 entity.is_active = input.is_active;
        //                 entity.can_login = input.can_login;

        //                 await _sysUserRepository.UpdateAsync(entity);
        //                 return ObjectMapper.Map<SysUserDtoOutput>(entity);
        //             }

        //             input.Id = 0;
        //             input.pk = null;
        //             input.is_active = 1;
        //             input.is_admin = 0;
        //             var newEntity = ObjectMapper.Map<SYS_USER>(input);
        //             newEntity.Id = await _sysUserRepository.InsertAndGetIdAsync(newEntity);
        //             return ObjectMapper.Map<SysUserDtoOutput>(newEntity);
        //         }

        public async Task<UserSaveOutput> Save(UserSaveInput input)
        {
            if (input == null)
            {
                throw new AppException("User input is required.");
            }
            input.agent_group_pks ??= new List<string>();
            input.shipper_group_pks ??= new List<string>();
            input.consignee_group_pks ??= new List<string>();
            input.warehouse_list ??= new List<string>();
            input.group_list ??= new List<string>();

            input.role_type = NormalizeInput(input.role_type)?.ToUpperInvariant();

            EBOOKING_SYS_USER user;
            if (input.Id > 0)
            {
                // update entity
                var entity = await _repositoryService.EbookingSysUserRepository.GetAllReadonly()
                    .Where(x => x.Id == input.Id && x.is_active == 1)
                    .FirstOrDefaultAsync();
                if (entity == null)
                    throw new AppException(L("RecordNotFound"));

                entity.login_name = input.login_name;
                entity.full_name = input.full_name;
                entity.email_address = input.email_address;
                entity.mobile_phone = input.mobile_phone;
                entity.is_active = input.is_active;
                entity.can_login = input.can_login;
                entity.country_code = input.country_code;
                entity.home_port = input.home_port;
                entity.org_header_pk = input.org_header_pk;
                entity.role_type = input.role_type;

                await _repositoryService.EbookingSysUserRepository.UpdateAsync(entity);
                user = entity;
            }
            else
            {
                input.Id = 0;
                input.pk = Guid.NewGuid().ToString();
                input.is_active = 1;
                input.is_admin = 0;
                var newEntity = ObjectMapper.Map<EBOOKING_SYS_USER>(input);
                newEntity.Id = await _repositoryService.EbookingSysUserRepository.InsertAndGetIdAsync(newEntity);
                user = newEntity;
            }

            await SaveWarehouseBindingsAsync();

            _repositoryService.EbookingSysGroupUserRepository.Delete(x =>
                x.user_pk == user.pk &&
                _repositoryService.EbookingSysGroupRepository.GetAllReadonly().Any(a => a.pk == x.group_pk && a.is_admin == "N"));
            foreach (var g in input.group_list)
            {
                await _repositoryService.EbookingSysGroupUserRepository.InsertAsync(new EBOOKING_SYS_GROUP_USER
                {
                    group_pk = g,
                    user_pk = user.pk,
                    Id = 0,
                    pk = Guid.NewGuid().ToString()
                });
            }
            if (input.agent_group_pks.Any())
            {
                _repositoryService.EbookingSysUserPartyGroupRepository.Delete(x =>
                    x.user_pk == user.pk && _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                    .Any(a => a.pk == x.group_pk && a.role_type == "AGENT"));
                foreach (var gg in input.agent_group_pks)
                {
                    await _repositoryService.EbookingSysUserPartyGroupRepository.InsertAsync(new EBOOKING_SYS_USER_PARTY_GROUP
                    {
                        Id = 0,
                        pk = Guid.NewGuid().ToString(),
                        user_pk = user.pk,
                        group_pk = gg,
                    });
                }
            }
            if (input.consignee_group_pks.Any())
            {
                _repositoryService.EbookingSysUserPartyGroupRepository.Delete(x =>
                    x.user_pk == user.pk && _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                    .Any(a => a.pk == x.group_pk && a.role_type == "CONSIGNEE"));
                foreach (var gg in input.consignee_group_pks)
                {
                    await _repositoryService.EbookingSysUserPartyGroupRepository.InsertAsync(new EBOOKING_SYS_USER_PARTY_GROUP
                    {
                        Id = 0,
                        pk = Guid.NewGuid().ToString(),
                        user_pk = user.pk,
                        group_pk = gg,
                    });
                }
            }
            if (input.shipper_group_pks.Any())
            {
                _repositoryService.EbookingSysUserPartyGroupRepository.Delete(x =>
                    x.user_pk == user.pk && _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                    .Any(a => a.pk == x.group_pk && a.role_type == "SHIPPER"));
                foreach (var gg in input.shipper_group_pks)
                {
                    await _repositoryService.EbookingSysUserPartyGroupRepository.InsertAsync(new EBOOKING_SYS_USER_PARTY_GROUP
                    {
                        Id = 0,
                        pk = Guid.NewGuid().ToString(),
                        user_pk = user.pk,
                        group_pk = gg,
                    });
                }
            }
            _cacheManager.GetUserSessionInfoCache().Clear();
            _cacheManager.GetUserPermissionCache().Clear();

            return new UserSaveOutput
            {
                Id = user.Id,
                login_name = user.login_name,
                pk = user.pk
            };

            async Task SaveWarehouseBindingsAsync()
            {
                await _repositoryService.EbookingSysUserWarehouseRepository.DeleteAsync(x => x.user_pk == user.pk);

                var distinctWarehousePks = (input.warehouse_list ?? Enumerable.Empty<string>())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                if (distinctWarehousePks.Count == 0)
                {
                    return;
                }

                var validWarehousePks = await _repositoryService.SysDeptRepository.GetAllReadonly()
                    .Where(x => distinctWarehousePks.Contains(x.pk) && x.is_warehouse == 1)
                    .Select(x => x.pk)
                    .ToListAsync();
                var validWarehousePkSet = validWarehousePks.ToHashSet(StringComparer.OrdinalIgnoreCase);

                foreach (var warehousePk in distinctWarehousePks.Where(validWarehousePkSet.Contains))
                {
                    await _repositoryService.EbookingSysUserWarehouseRepository.InsertAsync(
                        new EBOOKING_SYS_USER_WAREHOUSE
                        {
                            pk = Guid.NewGuid().ToString(),
                            user_pk = user.pk,
                            warehouse_pk = warehousePk,
                        });
                }
            }
        }

        public async Task<UserDetailOutput> Detail(string pk)
        {
            var query =
                       from user in _repositoryService.EbookingSysUserRepository.GetAllReadonly()
                       join orgItem in _repositoryService.OrgHeaderRepository.GetAllReadonly()
                           on user.org_header_pk equals orgItem.pk into orgLeftJoin
                       from org in orgLeftJoin.DefaultIfEmpty()
                       where user.pk == pk
                       select new UserDetailOutput
                       {
                           role_type = user.role_type,
                           can_login = user.can_login,
                           email_address = user.email_address,
                           Id = user.Id,
                           full_name = user.full_name,
                           is_active = user.is_active,
                           is_admin = user.is_admin,
                           last_logon_date = user.last_logon_date,
                           login_name = user.login_name,
                           mobile_phone = user.mobile_phone,
                           country_code = user.country_code,
                           home_port = user.home_port,
                           org_header_code = org.org_code,
                           org_header_name = org.org_full_name,
                           org_header_pk = user.org_header_pk,
                           pk = user.pk,
                           short_code = user.short_code,
                           work_extension = user.work_extension,
                           work_phone = user.work_phone
                       };
            var output = await query.FirstOrDefaultAsync();
            if (output == null)
            {
                throw new AppException("User Not Found.");
            }
            var addr = _repositoryService.OrgAddressRepository.GetAllReadonly()
                .Where(x => x.org_header == output.org_header_pk && x.is_active == 1 && x.address_type == "OFC")
                .FirstOrDefault();
            if (addr != null)
            {
                output.address1 = addr.address1;
                output.address2 = addr.address2;
            }
            output.warehouse_list = await (
                from userWarehouse in _repositoryService.EbookingSysUserWarehouseRepository.GetAllReadonly()
                join warehouse in _repositoryService.SysDeptRepository.GetAllReadonly()
                    on userWarehouse.warehouse_pk equals warehouse.pk
                where userWarehouse.user_pk == output.pk && warehouse.is_warehouse == 1
                select userWarehouse.warehouse_pk
            ).Distinct().ToListAsync();
            output.group_list = _repositoryService.EbookingSysGroupRepository.GetAllReadonly()
                .Where(x => x.is_active == 1 && _repositoryService.EbookingSysGroupUserRepository.GetAllReadonly()
                    .Any(a => a.group_pk == x.pk && a.user_pk == output.pk))
                    .Select(x => x.pk)
                    .ToList();
            output.party_groups = await (from binding in _repositoryService.EbookingSysUserPartyGroupRepository.GetAllReadonly()
                                         join partyGroup in _repositoryService.EbookingPartyGroupRepository.GetAllReadonly() on binding.group_pk equals partyGroup.pk
                                         where binding.user_pk == output.pk
                                         select new UserDetailPartyGroupDto
                                         {
                                             pk = partyGroup.pk,
                                             role_type = partyGroup.role_type,
                                             code = partyGroup.code,
                                             description = partyGroup.description,
                                             is_active = partyGroup.is_active
                                         }).Distinct().ToListAsync();
            output.agent_group_pks = output.party_groups.Where(x => x.role_type == "AGENT").Select(x => x.pk).ToList();
            output.consignee_group_pks = output.party_groups.Where(x => x.role_type == "CONSIGNEE").Select(x => x.pk).ToList();
            output.shipper_group_pks = output.party_groups.Where(x => x.role_type == "SHIPPER").Select(x => x.pk).ToList();
            return output;
        }

        public async Task ChangePassword(UserChangePasswordInput input)
        {
            if (string.IsNullOrWhiteSpace(input.pwd_old))
            {
                throw new AppException("Old password not null.");
            }
            if (string.IsNullOrWhiteSpace(input.pwd_new))
            {
                throw new AppException(L("PwdNewNotNull"));
            }
            if (string.IsNullOrWhiteSpace(input.pwd_new2))
            {
                throw new AppException(L("ConfirmPasswordCanNotNull"));
            }
            if (input.pwd_new != input.pwd_new2)
            {
                throw new AppException(L("TwoPasswordDifferent"));
            }
            var user_id = AbpSession.UserId ?? 0;
            var user = await _repositoryService.EbookingSysUserRepository
                .FirstOrDefaultAsync(a => a.Id == user_id);
            if (user == null)
            {
                throw new AppException(L("UserNotExists"));
            }
            if (user.password_hash != input.pwd_old)
            {
                throw new AppException("Old password incorrect.");
            }
            user.password_hash = input.pwd_new2;
            user.last_password_change_date = Clock.Now;

            await _repositoryService.EbookingSysUserRepository.UpdateAsync(user);
        }
        public async Task ChangeSetting(UserChangeSettingInput input)
        {
            try
            {
                if (AbpSession.UserId.HasValue)
                {
                    await _settingManager.ChangeSettingForUserAsync(new Abp.UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value),
                        input.setting_name, input.setting_value);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("update user setting fail", ex);
            }
        }
    }
}
