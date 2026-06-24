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
        public UserApplication(IAppSqlServerRepository appSqlServerRepository,
                IRepositoryService repositoryService,
                ISessionManager sessionManager,
                IUserManager userManager, ICacheManager cacheManager, ISettingManager settingManager)
        {
            _appSqlServerRepository = appSqlServerRepository;
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
            _userManager = userManager;
            _cacheManager = cacheManager;
            _settingManager = settingManager;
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
        //         public async Task<UserLoginDtoOutput> SwitchBranch(UserSwitchBranchInput input)
        //         {
        //             if (string.IsNullOrWhiteSpace(input.company_pk))
        //             {
        //                 throw new AppException("select a company");
        //             }
        //             if (string.IsNullOrWhiteSpace(input.branch_pk))
        //             {
        //                 throw new AppException("select a branch");
        //             }
        //             var userId = AbpSession.UserId ?? 0;
        //             var u = await _repositoryService.EbookingSysUserRepository.GetAll()
        //                .Where(a => a.Id == userId)
        //                .FirstOrDefaultAsync();
        //             var user = ObjectMapper.Map<UserLoginDtoOutput>(u);

        //             var ss = await _appSqlServerRepository.QueryAsync<CompanyAndBranchRecord>(@"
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
        //             if (ss.Any())
        //             {
        //                 var b = ss.FirstOrDefault(a => a.company_pk == input.company_pk);
        //                 if (b != default)
        //                 {
        //                     user.last_login_company_pk = b.company_pk;
        //                 }
        //                 else
        //                 {
        //                     throw new AppException("Company not found.");
        //                 }
        //             }
        //             else
        //             {
        //                 throw new AppException(L("BranchNotFound"));
        //             }


        //             user.last_login_company_pk = input.company_pk;
        //             user.last_logon_branch = input.branch_pk;
        //             user.last_logon_department = input.dept_pk;

        //             CurrentUnitOfWork.Completed += (sender, args) =>
        //             {
        //                 u.last_logon_branch = user.current_login_branch_pk;
        //                 u.last_logon_department = user.current_login_dept_pk;
        //                 u.last_logon_date = Clock.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //                 _sysUserRepository.UpdateAsync(u);
        //             };
        //             return user;
        //         }
        public async Task<UserInformationDto> QuerySwitchTbl()
        {
            var user_id = AbpSession.UserId ?? 0;
            return await _userManager.UserInformation(user_id);
        }
        public async Task<UserSessionInfoDto> Session()
        {
            return await _sessionManager.UserSession();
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

        //         public async Task Delete(long id)
        //         {
        //             var entity = await _sysUserRepository.FirstOrDefaultAsync(x => x.Id == id && x.is_active == 1);
        //             if (entity == null)
        //                 throw new AppException(L("RecordNotFound"));

        //             entity.is_active = 0;
        //             await _sysUserRepository.UpdateAsync(entity);
        //         }

        //         public async Task<UserQueryAllOutput> QueryAll(UserQueryAllInput input)
        //         {
        //             var output = new UserQueryAllOutput();
        //             var cache = _cacheManager.GetUserQueryAllCache();
        //             var cacheKey = $"Query_{input.ToJson().ToMd5()}";
        //             var list = await cache.GetAsync(cacheKey, async () =>
        //             {
        //                 var dp = new Dapper.DynamicParameters();
        //                 var whereIf = string.Empty;
        //                 if (!string.IsNullOrWhiteSpace(input.query))
        //                 {
        //                     whereIf += " AND (t.login_name LIKE @query OR t.full_name LIKE @query OR t.email_address LIKE @query OR t.pk = @pk) ";
        //                     dp.Add("query", $"%{input.query}%");
        //                     dp.Add("pk", $"{input.query}");
        //                 }
        //                 var list = await _appSqlServerRepository.QueryAsync<UserQueryAllDto>($@"
        // SELECT t.*
        // FROM [dbo].[sys_user] t
        // WHERE t.is_active = 1
        //     {whereIf}
        // ORDER BY t.Id ASC
        // ", dp);
        //                 return list.AsList();
        //             });
        //             output.list = list;
        //             return output;
        //         }

        //         public async Task<SysUserDtoOutput> Detail(long? id, string pk)
        //         {
        //             SYS_USER entity = null;
        //             if (id.HasValue && id.Value > 0)
        //             {
        //                 entity = await _sysUserRepository.GetAllReadonly()
        //                     .Where(x => x.Id == id.Value && x.is_active == 1)
        //                     .FirstOrDefaultAsync();
        //             }
        //             else if (!string.IsNullOrWhiteSpace(pk))
        //             {
        //                 entity = await _sysUserRepository.GetAllReadonly()
        //                     .Where(x => x.pk == pk && x.is_active == 1)
        //                     .FirstOrDefaultAsync();
        //             }

        //             if (entity == null)
        //             {
        //                 throw new AppException(L("RecordNotFound"));
        //             }

        //             return ObjectMapper.Map<SysUserDtoOutput>(entity);
        //         }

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
