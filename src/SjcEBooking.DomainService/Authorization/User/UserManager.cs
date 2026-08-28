using Abp.Authorization;
using Abp.Configuration.Startup;
using Abp.Runtime.Caching;
using Dapper;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.DomainService.Authorization.User.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using System;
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
                org_header_pk = cacheItem.org_header_pk,
                org_code = cacheItem.org_code,
                org_full_name = cacheItem.org_full_name
            };
        }
        private async Task<UserPermissionCacheItem> GetUserPermissionCacheItemAsync(long userId)
        {
            var cacheKey = userId + "@" + SjcEBookingConsts.TenantId;
            var cache = _cacheManager.GetUserPermissionCache();
            cache.DefaultSlidingExpireTime = TimeSpan.FromMinutes(1);
            return await cache.GetAsync(cacheKey, async () =>
            {
                var user = await _repositoryService.EbookingSysUserRepository
                    .FirstOrDefaultAsync(a => a.Id == userId);
                if (user == null)
                {
                    return null;
                }

                var newCacheItem = new UserPermissionCacheItem()
                {
                    user_id = user.Id,
                    org_header_pk = user.org_header_pk
                };

                var groupPermissionNames = await (
                    from groupUser in _repositoryService.EbookingSysGroupUserRepository.GetAllReadonly()
                    join groupEntity in _repositoryService.EbookingSysGroupRepository.GetAllReadonly()
                        on groupUser.group_pk equals groupEntity.pk
                    join permissionName in _repositoryService.EbookingSysGroupPermissionNameRepository.GetAllReadonly()
                        on groupEntity.pk equals permissionName.group_pk
                    where groupUser.user_pk == user.pk
                        && groupEntity.is_active == 1
                        && !string.IsNullOrWhiteSpace(permissionName.permission_name)
                    select permissionName.permission_name
                ).Distinct().ToListAsync();
                foreach (var permissionName in groupPermissionNames)
                {
                    newCacheItem.permission_names.Add(permissionName);
                }

                if (!string.IsNullOrWhiteSpace(newCacheItem.org_header_pk))
                {
                    var d = await _repositoryService.OrgHeaderRepository.GetAllReadonly()
                        .Where(a => a.pk == newCacheItem.org_header_pk)
                        .FirstOrDefaultAsync();
                    if (d != null)
                    {
                        newCacheItem.org_code = d.org_code;
                        newCacheItem.org_full_name = d.org_full_name;
                    }
                }

                return newCacheItem;
            });
        }
    }
}
