using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Localization;
using Abp.Runtime.Caching;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.Group.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.DomainService.Authorization.User;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Group
{
    public class GroupApplication : SjcEBookingApplicationBase, IGroupApplication
    {
        private readonly ICacheManager _cacheManager;
        private readonly ILocalizationContext _localizationContext;
        private readonly IPermissionManager _permissionManager;
        private readonly IRepositoryService _repositoryService;

        public GroupApplication(
            IRepositoryService repositoryService,
            IPermissionManager permissionManager,
            ILocalizationContext localizationContext,
            ICacheManager cacheManager)
        {
            _repositoryService = repositoryService;
            _permissionManager = permissionManager;
            _localizationContext = localizationContext;
            _cacheManager = cacheManager;
        }

        public async Task<PagedResultDto<EbookingSysGroupDtoOutput>> QueryPage(GroupQueryInput input)
        {
            input ??= new GroupQueryInput();
            var query = _repositoryService.EbookingSysGroupRepository.GetAllReadonly();
            query = EbookingSystemQuery.ApplyGroups(query, input);

            var totalCount = await query.CountAsync();
            query = !string.IsNullOrWhiteSpace(input.Sorting) &&
                    input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase)
                ? query.OrderByDescending(x => x.Id)
                : query.OrderBy(x => x.Id);

            var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();
            var dtos = ObjectMapper.Map<List<EbookingSysGroupDtoOutput>>(items);
            return new PagedResultDto<EbookingSysGroupDtoOutput>(totalCount, dtos);
        }

        public async Task<GroupAllPermissionOutput> AllPermission()
        {
            var rootPermissions = _permissionManager.GetAllPermissions()
                .Where(x => x.Parent == null)
                .ToList();

            return await Task.FromResult(new GroupAllPermissionOutput
            {
                list = GetChildrenPermission(rootPermissions),
            });
        }

        public async Task<GroupDetailOutput> Detail(string pk)
        {
            if (string.IsNullOrWhiteSpace(pk))
            {
                throw new AppException(L("RecordNotFound"));
            }

            var group = await _repositoryService.EbookingSysGroupRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == pk);
            if (group == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            var groupPk = group.pk;
            var users = await (
                from user in _repositoryService.EbookingSysUserRepository.GetAllReadonly()
                join groupUser in _repositoryService.EbookingSysGroupUserRepository.GetAllReadonly()
                    on user.pk equals groupUser.user_pk
                where groupUser.group_pk == groupPk && user.is_active == 1
                orderby user.login_name
                select user
            ).ToListAsync();

            var permissionNames = await _repositoryService.EbookingSysGroupPermissionNameRepository
                .GetAllReadonly()
                .Where(x => x.group_pk == groupPk && !string.IsNullOrWhiteSpace(x.permission_name))
                .Select(x => x.permission_name)
                .ToListAsync();

            return new GroupDetailOutput
            {
                group_detail = ObjectMapper.Map<EbookingSysGroupDtoOutput>(group),
                users = ObjectMapper.Map<List<EbookingSysUserDtoOutput>>(users),
                permission_names = BuildDistinctPermissionNames(permissionNames),
            };
        }

        public async Task<GroupSaveOutput> Save(GroupSaveInput input)
        {
            input ??= new GroupSaveInput();
            input.group_detail ??= new EbookingSysGroupCreateUpdateDtoInput();
            input.selected_user_pks ??= new List<string>();
            input.permission_names ??= new List<string>();

            var groupInput = input.group_detail;
            if (string.IsNullOrWhiteSpace(groupInput.code))
            {
                throw new AppException("Group Code is required.");
            }

            EBOOKING_SYS_GROUP group;
            if (groupInput.Id > 0)
            {
                group = await _repositoryService.EbookingSysGroupRepository.GetAll()
                    .FirstOrDefaultAsync(x => x.Id == groupInput.Id);
                if (group == null)
                {
                    throw new AppException(L("RecordNotFound"));
                }

                group.code = groupInput.code;
                group.desc = groupInput.desc;
                group.is_active = groupInput.is_active;
                await _repositoryService.EbookingSysGroupRepository.UpdateAsync(group);

                await _repositoryService.EbookingSysGroupUserRepository.DeleteAsync(x => x.group_pk == group.pk);
                await _repositoryService.EbookingSysGroupPermissionNameRepository.DeleteAsync(x => x.group_pk == group.pk);
            }
            else
            {
                groupInput.Id = 0;
                groupInput.pk = Guid.NewGuid().ToString();
                groupInput.is_admin = "N";
                groupInput.is_active = groupInput.is_active == 0 ? 0 : 1;

                group = ObjectMapper.Map<EBOOKING_SYS_GROUP>(groupInput);
                group.Id = await _repositoryService.EbookingSysGroupRepository.InsertAndGetIdAsync(group);
            }

            var groupPk = group.pk;
            var distinctUserPks = input.selected_user_pks
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            foreach (var userPk in distinctUserPks)
            {
                await _repositoryService.EbookingSysGroupUserRepository.InsertAsync(new EBOOKING_SYS_GROUP_USER
                {
                    pk = Guid.NewGuid().ToString(),
                    group_pk = groupPk,
                    user_pk = userPk,
                });
            }

            foreach (var permissionName in BuildSavePermissionNames(input.permission_names))
            {
                await _repositoryService.EbookingSysGroupPermissionNameRepository.InsertAsync(new EBOOKING_SYS_GROUP_PERMISSION_NAME
                {
                    pk = Guid.NewGuid().ToString(),
                    group_pk = groupPk,
                    permission_name = permissionName,
                });
            }

            _cacheManager.GetUserPermissionCache().Clear();

            return new GroupSaveOutput
            {
                Id = group.Id,
                pk = groupPk,
            };
        }

        public static List<string> BuildDistinctPermissionNames(IEnumerable<string> permissionNames)
        {
            return (permissionNames ?? Enumerable.Empty<string>())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static List<string> BuildUserGroupPermissionNames(
            string userPk,
            IEnumerable<EBOOKING_SYS_GROUP_USER> groupUsers,
            IEnumerable<EBOOKING_SYS_GROUP> groups,
            IEnumerable<EBOOKING_SYS_GROUP_PERMISSION_NAME> permissionNames)
        {
            if (string.IsNullOrWhiteSpace(userPk))
            {
                return new List<string>();
            }

            var activeGroupPks = (groups ?? Enumerable.Empty<EBOOKING_SYS_GROUP>())
                .Where(x => x.is_active == 1 && !string.IsNullOrWhiteSpace(x.pk))
                .Select(x => x.pk)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var userGroupPks = (groupUsers ?? Enumerable.Empty<EBOOKING_SYS_GROUP_USER>())
                .Where(x => x.user_pk == userPk && !string.IsNullOrWhiteSpace(x.group_pk) && activeGroupPks.Contains(x.group_pk))
                .Select(x => x.group_pk)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return BuildDistinctPermissionNames((permissionNames ?? Enumerable.Empty<EBOOKING_SYS_GROUP_PERMISSION_NAME>())
                .Where(x => !string.IsNullOrWhiteSpace(x.group_pk) && userGroupPks.Contains(x.group_pk))
                .Select(x => x.permission_name));
        }

        private List<string> BuildSavePermissionNames(IEnumerable<string> permissionNames)
        {
            var savePermissionNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var permissionName in BuildDistinctPermissionNames(permissionNames))
            {
                var permission = _permissionManager.GetPermissionOrNull(permissionName);
                if (permission == null)
                {
                    continue;
                }

                AddPermissionWithParents(permission, savePermissionNames);
            }

            return savePermissionNames.ToList();
        }

        private static void AddPermissionWithParents(Permission permission, HashSet<string> permissionNames)
        {
            if (permission == null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(permission.Name) &&
                permission.Name != PermissionNameConsts.PERMISSION_ROOT)
            {
                permissionNames.Add(permission.Name);
            }

            if (permission.Parent != null)
            {
                AddPermissionWithParents(permission.Parent, permissionNames);
            }
        }

        private List<GroupAllPermissionDto> GetChildrenPermission(IEnumerable<Permission> permissions)
        {
            var list = new List<GroupAllPermissionDto>();
            foreach (var permission in permissions)
            {
                var dto = new GroupAllPermissionDto
                {
                    permission_name = permission.Name,
                    display_name = permission.DisplayName.Localize(_localizationContext),
                };
                if (permission.Children.Any())
                {
                    var children = GetChildrenPermission(permission.Children);
                    if (children.Count > 0)
                    {
                        dto.children = children;
                    }
                }

                list.Add(dto);
            }

            return list;
        }
    }
}
