// using Abp.Application.Services.Dto;
// using Abp.Authorization;
// using Abp.Localization;
// using Dapper;
// using Facade;
// using InfinityPortal.Application.Role.Dto;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Currency;
// using SjcEBooking.Application.Group.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Authorization;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Group
// {
//     public class GroupApplication : SjcEBookingApplicationBase, IGroupApplication
//     {
//         private readonly ILocalizationContext _localizationContext;
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly IRepositoryService _repositoryService;

//         public GroupApplication(ILocalizationContext localizationContext,
//             IRepositoryService repositoryService,
//             IAppSqlServerRepository appSqlServerRepository)
//         {
//             _localizationContext = localizationContext;
//             _repositoryService = repositoryService;
//             _appSqlServerRepository = appSqlServerRepository;
//         }

//         public async Task<GroupAllPermissionOutput> AllPermission()
//         {
//             var output = new GroupAllPermissionOutput();
//             var allPermission = PermissionManager.GetAllPermissions();
//             var root = allPermission.Where(a => a.Parent == null);
//             output.list = GetChildrenPermission(root);
//             await Task.CompletedTask;
//             return output;
//         }

//         public async Task<PagedResultDto<SysGroupDtoOutput>> QueryPage(GroupQueryInput input)
//         {
//             input ??= new GroupQueryInput();
//             input.filters ??= new List<GroupQueryInputDto>();

//             var query = _repositoryService.SysGroupRepository.GetAll();

//             foreach (var f in input.filters)
//             {
//                 if (string.IsNullOrWhiteSpace(f?.key) || string.IsNullOrWhiteSpace(f.val))
//                 {
//                     continue;
//                 }

//                 if (f.key == "code")
//                 {
//                     query = ApplyStringFilter(query, x => x.code, f.op, f.val);
//                 }
//                 else if (f.key == "desc")
//                 {
//                     query = ApplyStringFilter(query, x => x.desc, f.op, f.val);
//                 }
//                 else if (f.key == "is_admin")
//                 {
//                     query = ApplyStringFilter(query, x => x.is_admin, f.op, f.val);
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

//             var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();
//             var dtos = items.Select(x => ObjectMapper.Map<SysGroupDtoOutput>(x)).ToList();
//             return new PagedResultDto<SysGroupDtoOutput>(totalCount, dtos);
//         }

//         public async Task<GroupDetailOutput> Detail(long? id, string pk)
//         {
//             SYS_GROUP entity = null;
//             if (id.HasValue && id.Value > 0)
//             {
//                 entity = await _repositoryService.SysGroupRepository.GetAll().FirstOrDefaultAsync(x => x.Id == id.Value);
//             }
//             else if (!string.IsNullOrWhiteSpace(pk))
//             {
//                 entity = await _repositoryService.SysGroupRepository.GetAll().FirstOrDefaultAsync(x => x.pk == pk);
//             }

//             if (entity == null)
//             {
//                 throw new AppException(L("RecordNotFound"));
//             }

//             var output = new GroupDetailOutput
//             {
//                 group_detail = ObjectMapper.Map<SysGroupDtoOutput>(entity),
//             };

//             var users = from o in _repositoryService.SysUserRepository.GetAllReadonly()
//                         where _repositoryService.SysGroupUserRepository.GetAllReadonly()
//                             .Any(g => g.user_pk == o.pk && g.group_pk == entity.pk)
//                         select o;

//             output.users = ObjectMapper.Map<List<SysUserDtoOutput>>(users.ToList());
//             var dic = new Dictionary<string, GroupPermissionRowOutput>();
//             await _appSqlServerRepository.QueryAsync<GroupPermissionRowOutput, SysGroupPermissionNameDtoOutput, GroupPermissionRowOutput>(@"
// select t.*,
//     t1.code AS company_code,
//     t1.name as company_name,
//     t2.code as branch_code,
//     t2.branch_name AS branch_name,
//     t3.code as dept_code,
//     t3.code as dept_name,
//     t.pk as group_permission_pk,
//     t4.permission_name
// from [dbo].[sys_group_permission] t
//     left join [dbo].[sys_company] t1 on t1.pk = t.company_pk
//     LEFT JOIN [dbo].[sys_branch] t2 on t2.pk = t.branch_pk
//     LEFT JOIN [dbo].[sys_dept] t3 on t3.pk = t.dept_pk
//     left join [dbo].[sys_group_permission_name] t4 on t4.group_permission_pk = t.pk
// WHERE t.group_pk = @group_pk
// ", (a, b) =>
//             {
//                 if (!dic.TryGetValue(a.pk, out var e))
//                 {
//                     e = a;
//                     e.permission_names = new List<string>();
//                     dic.Add(e.pk, e);
//                 }
//                 if (b is not null && !string.IsNullOrWhiteSpace(b.group_permission_pk)
//                     && !string.IsNullOrWhiteSpace(b.permission_name))
//                 {
//                     e.permission_names.Add(b.permission_name);
//                 }
//                 return e;
//             }, new { group_pk = entity.pk }, splitOn: "group_permission_pk");
//             output.permission_rows = dic.Values.AsList();

//             return output;
//         }

//         public async Task<GroupSaveOutput> Save(GroupSaveInput input)
//         {
//             input ??= new GroupSaveInput();
//             input.group_detail ??= new SysGroupCreateUpdateDtoInput();
//             input.selected_user_pks ??= new List<string>();
//             input.permission_rows ??= new List<GroupPermissionRowInput>();

//             var groupInput = input.group_detail;
//             SYS_GROUP groupEntity;
//             if (groupInput.Id > 0)
//             {
//                 groupEntity = await _repositoryService.SysGroupRepository.GetAll()
//                     .FirstOrDefaultAsync(x => x.Id == groupInput.Id);
//                 if (groupEntity == null)
//                 {
//                     throw new AppException(L("RecordNotFound"));
//                 }
//                 groupEntity.code = groupInput.code;
//                 groupEntity.desc = groupInput.desc;
//                 groupEntity.is_active = groupInput.is_active;
//                 await _repositoryService.SysGroupRepository.UpdateAsync(groupEntity);

//                 // delete group user
//                 await _repositoryService.SysGroupUserRepository.DeleteAsync(a => a.group_pk == groupEntity.pk);
//                 // delete Permission
//                 var permissions = await _repositoryService.SysGroupPermissionRepository.GetAll()
//                     .Where(x => x.group_pk == groupEntity.pk)
//                     .ToListAsync();

//                 var permissionPks = permissions.Select(x => x.pk).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
//                 if (permissionPks.Count > 0)
//                 {
//                     await _repositoryService.SysGroupPermissionNameRepository
//                        .DeleteAsync(a => permissionPks.Contains(a.group_permission_pk));
//                 }
//                 await _repositoryService.SysGroupPermissionRepository.DeleteAsync(x => x.group_pk == groupEntity.pk);

//             }
//             else
//             {
//                 groupInput.Id = 0;
//                 groupInput.pk = Guid.NewGuid().ToString();
//                 groupInput.is_admin = "N";
//                 groupInput.is_active = groupInput.is_active;

//                 groupEntity = ObjectMapper.Map<SYS_GROUP>(groupInput);
//                 groupEntity.Id = await _repositoryService.SysGroupRepository.InsertAndGetIdAsync(groupEntity);
//             }

//             var groupPk = groupEntity.pk;

//             var distinctUserPks = (input.selected_user_pks ?? new List<string>())
//                            .Where(x => !string.IsNullOrWhiteSpace(x))
//                            .Distinct(StringComparer.OrdinalIgnoreCase)
//                            .ToList();

//             foreach (var userPk in distinctUserPks)
//             {
//                 await _repositoryService.SysGroupUserRepository.InsertAsync(new SYS_GROUP_USER
//                 {
//                     group_pk = groupPk,
//                     user_pk = userPk,
//                 });
//             }

//             foreach (var row in input.permission_rows ?? new List<GroupPermissionRowInput>())
//             {
//                 if (string.IsNullOrWhiteSpace(row.branch_pk)
//                     && string.IsNullOrWhiteSpace(row.company_pk)
//                     && string.IsNullOrWhiteSpace(row.dept_pk))
//                 {
//                     continue;
//                 }
//                 var permissionPk = Guid.NewGuid().ToString();
//                 await _repositoryService.SysGroupPermissionRepository.InsertAsync(new SYS_GROUP_PERMISSION
//                 {
//                     pk = permissionPk,
//                     group_pk = groupPk,
//                     company_pk = row.company_pk,
//                     branch_pk = row.branch_pk,
//                     dept_pk = row.dept_pk,
//                     is_allow = string.IsNullOrWhiteSpace(row.is_allow) ? "Y" : row.is_allow,
//                 });
//                 var savePermissionNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
//                 foreach (var p in row.permission_names ?? new List<string>())
//                 {
//                     var pp = PermissionManager.GetPermissionOrNull(p);
//                     if (pp != null)
//                     {
//                         savePermissionNames.Add(pp.Name);
//                         // var parentNames = GetParentName(pp, new List<string>());
//                         // foreach (var parentName in parentNames)
//                         // {
//                         //     if (!string.IsNullOrWhiteSpace(parentName)
//                         //         && parentName != PermissionNameConsts.PERMISSION_ROOT)
//                         //     {
//                         //         savePermissionNames.Add(parentName);
//                         //     }
//                         // }
//                     }
//                 }

//                 foreach (var permissionName in savePermissionNames)
//                 {
//                     await _repositoryService.SysGroupPermissionNameRepository.InsertAsync(new SYS_GROUP_PERMISSION_NAME
//                     {
//                         group_permission_pk = permissionPk,
//                         permission_name = permissionName,
//                     });
//                 }
//             }
//             return new GroupSaveOutput
//             {
//                 Id = groupEntity.Id,
//                 pk = groupPk
//             };
//         }

//         public async Task<List<GroupDeptOptionOutput>> DeptOptions(string query)
//         {
//             var q = _repositoryService.SysDeptRepository.GetAll().Where(x => x.is_active == 1);
//             if (!string.IsNullOrWhiteSpace(query))
//             {
//                 var keyword = query.Trim();
//                 q = q.Where(x => x.code.Contains(keyword) || x.desc.Contains(keyword));
//             }

//             return await q.OrderBy(x => x.code).Take(500).Select(x => new GroupDeptOptionOutput
//             {
//                 id = x.Id,
//                 pk = x.pk,
//                 code = x.code,
//                 desc = x.desc,
//             }).ToListAsync();
//         }

//         private List<GroupAllPermissionDto> GetChildrenPermission(IEnumerable<Permission> ps)
//         {
//             var pList = new List<GroupAllPermissionDto>();
//             foreach (var c in ps)
//             {
//                 var dto = new GroupAllPermissionDto
//                 {
//                     permission_name = c.Name,
//                     display_name = c.DisplayName.Localize(_localizationContext),
//                 };
//                 if (c.Children.Any())
//                 {
//                     var children = GetChildrenPermission(c.Children);
//                     if (children.Count > 0)
//                     {
//                         dto.children = children;
//                     }
//                 }
//                 pList.Add(dto);
//             }
//             return pList;
//         }

//         private List<string> GetParentName(Permission p, List<string> list)
//         {
//             if (list == null)
//             {
//                 list = new List<string>();
//             }
//             if (p == null)
//             {
//                 return list;
//             }

//             list.Add(p.Name);
//             if (p.Parent != null)
//             {
//                 return GetParentName(p.Parent, list);
//             }
//             return list;
//         }
//         private static IQueryable<SYS_GROUP> ApplyStringFilter(IQueryable<SYS_GROUP> query, System.Linq.Expressions.Expression<Func<SYS_GROUP, string>> selector, string op, string val)
//         {
//             return op switch
//             {
//                 "Equal" => query.Where(Equal(selector, val)),
//                 "Not Equal" => query.Where(NotEqual(selector, val)),
//                 "Contain" => query.Where(Contains(selector, val)),
//                 "Not Contain" => query.Where(NotContains(selector, val)),
//                 _ => query.Where(Equal(selector, val)),
//             };
//         }

//         private static System.Linq.Expressions.Expression<Func<T, bool>> Equal<T>(System.Linq.Expressions.Expression<Func<T, string>> selector, string value)
//         {
//             return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(
//                 System.Linq.Expressions.Expression.Equal(selector.Body, System.Linq.Expressions.Expression.Constant(value)),
//                 selector.Parameters);
//         }

//         private static System.Linq.Expressions.Expression<Func<T, bool>> NotEqual<T>(System.Linq.Expressions.Expression<Func<T, string>> selector, string value)
//         {
//             return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(
//                 System.Linq.Expressions.Expression.NotEqual(selector.Body, System.Linq.Expressions.Expression.Constant(value)),
//                 selector.Parameters);
//         }

//         private static System.Linq.Expressions.Expression<Func<T, bool>> Contains<T>(System.Linq.Expressions.Expression<Func<T, string>> selector, string value)
//         {
//             var body = System.Linq.Expressions.Expression.AndAlso(
//                 System.Linq.Expressions.Expression.NotEqual(selector.Body, System.Linq.Expressions.Expression.Constant(null, typeof(string))),
//                 System.Linq.Expressions.Expression.Call(selector.Body, nameof(string.Contains), null, System.Linq.Expressions.Expression.Constant(value)));

//             return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(body, selector.Parameters);
//         }

//         private static System.Linq.Expressions.Expression<Func<T, bool>> NotContains<T>(System.Linq.Expressions.Expression<Func<T, string>> selector, string value)
//         {
//             var contains = Contains(selector, value);
//             var body = System.Linq.Expressions.Expression.Not(contains.Body);
//             return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(body, contains.Parameters);
//         }
//     }
// }
