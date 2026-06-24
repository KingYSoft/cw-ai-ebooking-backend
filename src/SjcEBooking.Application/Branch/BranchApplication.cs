// using Abp.Application.Services.Dto;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Branch.Dto;
// using SjcEBooking.Application.Organization.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Branch
// {
//     public class BranchApplication : SjcEBookingApplicationBase, IBranchApplication
//     {
//         private readonly ISysBranchRepository _sysBranchRepository;
//         private readonly ISessionManager _sessionManager;
//         private readonly IAppSqlServerRepository _appSqlServerRepository;

//         public BranchApplication(ISysBranchRepository sysBranchRepository
//             , ISessionManager sessionManager
//             , IAppSqlServerRepository appSqlServerRepository)
//         {
//             _sysBranchRepository = sysBranchRepository;
//             _sessionManager = sessionManager;
//             _appSqlServerRepository = appSqlServerRepository;

//         }

//         public async Task<PagedResultDto<SysBranchDtoOutput>> QueryPage(BranchQueryInput input)
//         {
//             input ??= new BranchQueryInput();
//             input.filters ??= new List<BranchQueryInputDto>();

//             var query = _sysBranchRepository.GetAll().Where(x => x.is_active == 1);

//             foreach (var f in input.filters)
//             {
//                 if (string.IsNullOrWhiteSpace(f.val))
//                     continue;

//                 if (f.key == "code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.code.Contains(f.val));
//                 }
//                 if (f.key == "branch_name")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.branch_name == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.branch_name != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.branch_name.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.branch_name.Contains(f.val));
//                 }
//                 if (f.key == "address1")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.address1 == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.address1 != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.address1.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.address1.Contains(f.val));
//                 }
//                 if (f.key == "address2")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.address2 == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.address2 != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.address2.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.address2.Contains(f.val));
//                 }
//                 if (f.key == "address3")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.address3 == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.address3 != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.address3.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.address3.Contains(f.val));
//                 }
//                 if (f.key == "city")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.city == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.city != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.city.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.city.Contains(f.val));
//                 }
//                 if (f.key == "state")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.state == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.state != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.state.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.state.Contains(f.val));
//                 }
//                 if (f.key == "postal_code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.postal_code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.postal_code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.postal_code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.postal_code.Contains(f.val));
//                 }
//                 if (f.key == "country_code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.country_code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.country_code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.country_code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.country_code.Contains(f.val));
//                 }
//                 if (f.key == "phone")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.phone == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.phone != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.phone.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.phone.Contains(f.val));
//                 }
//                 if (f.key == "fax")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.fax == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.fax != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.fax.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.fax.Contains(f.val));
//                 }
//                 if (f.key == "email")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.email == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.email != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.email.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.email.Contains(f.val));
//                 }
//                 if (f.key == "home_port")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.home_port == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.home_port != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.home_port.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.home_port.Contains(f.val));
//                 }
//                 if (f.key == "org_code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.org_code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.org_code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.org_code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.org_code.Contains(f.val));
//                 }
//                 if (f.key == "system_company")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.system_company == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.system_company != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.system_company.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.system_company.Contains(f.val));
//                 }
//                 if (f.key == "accounting_group_code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.accounting_group_code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.accounting_group_code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.accounting_group_code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.accounting_group_code.Contains(f.val));
//                 }
//                 if (f.key == "id")
//                 {
//                     if (f.op == "Equal" && long.TryParse(f.val, out long id))
//                         query = query.Where(x => x.Id == id);
//                 }
//                 if (f.key == "pk")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.pk == f.val);
//                 }
//             }

//             if (!string.IsNullOrWhiteSpace(input.query))
//             {
//                 query = query.Where(a => a.code.Contains(input.query) || a.branch_name.Contains(input.query));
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

//             var dtos = items.Select(x => ObjectMapper.Map<SysBranchDtoOutput>(x)).ToList();

//             return new PagedResultDto<SysBranchDtoOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         public async Task<SysBranchDtoOutput> Save(SysBranchCreateUpdateDtoInput input)
//         {
//             if (input.Id > 0)
//             {
//                 var entity = await _sysBranchRepository.GetAllReadonly()
//                     .Where(x => x.Id == input.Id && x.is_active == 1)
//                     .FirstOrDefaultAsync();
//                 if (entity == null)
//                     throw new AppException(L("RecordNotFound"));

//                 entity.code = input.code;
//                 entity.is_active = input.is_active;
//                 entity.branch_name = input.branch_name;
//                 entity.address1 = input.address1;
//                 entity.address2 = input.address2;
//                 entity.address3 = input.address3;
//                 entity.city = input.city;
//                 entity.state = input.state;
//                 entity.postal_code = input.postal_code;
//                 entity.country_code = input.country_code;
//                 entity.phone = input.phone;
//                 entity.fax = input.fax;
//                 entity.email = input.email;
//                 entity.home_port = input.home_port;
//                 entity.org_code = input.org_code;
//                 entity.system_company = input.system_company;
//                 entity.accounting_group_code = input.accounting_group_code;

//                 await _sysBranchRepository.UpdateAsync(entity);
//                 return ObjectMapper.Map<SysBranchDtoOutput>(entity);
//             }

//             input.Id = 0;
//             input.pk = null;
//             input.is_active = 1;
//             var newEntity = ObjectMapper.Map<SYS_BRANCH>(input);
//             newEntity.Id = await _sysBranchRepository.InsertAndGetIdAsync(newEntity);
//             return ObjectMapper.Map<SysBranchDtoOutput>(newEntity);
//         }

//         public async Task Delete(long id)
//         {
//             var entity = await _sysBranchRepository.FirstOrDefaultAsync(x => x.Id == id && x.is_active == 1);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             entity.is_active = 0;
//             await _sysBranchRepository.UpdateAsync(entity);
//         }

//         /// <summary>
//         /// 根据PK 或者 Code  获取 Branch信息
//         /// </summary>
//         /// <returns></returns>
//         public async Task<SysBranchDtoOutput> GetByPk(GetBranchInput input)
//         {
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;

//             var userSession = await _sessionManager.UserSession();
//             //if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             //    throw new AppException(L("UserBranchNotFound"));


//             //var userBranchPk = string.IsNullOrEmpty(input.Pk)?userSession.branch_pk:input.Pk;
//             var userBranchPk = string.IsNullOrEmpty(input.Pk) ? "650A11BD-EFFB-41EE-9BAB-654E8E0B9AEE" : input.Pk;
//             var userBranchCode = string.IsNullOrEmpty(input.Code) ? userSession.branch_code : input.Code;

//             if (!string.IsNullOrWhiteSpace(userBranchPk))
//             {
//                 whereIf += " AND (UPPER(pk) = UPPER(@queryPk)) ";
//                 dp.Add("queryPk", userBranchPk);
//             }
//             if (!string.IsNullOrWhiteSpace(userBranchCode))
//             {
//                 whereIf += " AND (UPPER(code) = UPPER(@queryCode)) ";
//                 dp.Add("queryCode", userBranchCode);
//             }

//             var query = $@" SELECT  TOP 1 * FROM [dbo].SYS_BRANCH WHERE 1=1 {whereIf}   ";
//             var result = await _appSqlServerRepository.QueryAsync<SysBranchDtoOutput>(
//                 query,
//                 dp
//             );
//             return result?.FirstOrDefault();
//         }
//     }
// }
