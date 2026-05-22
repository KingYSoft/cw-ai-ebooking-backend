using Abp.Runtime.Caching;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Authorization.User;

namespace SjcEBooking.DomainService.Authorization
{
    public static class UserCacheManagerExtensions
    {
        public static ITypedCache<string, UserPermissionCacheItem> GetUserPermissionCache(this ICacheManager cacheManager)
        {
            return cacheManager.GetCache<string, UserPermissionCacheItem>(UserPermissionCacheItem.CacheStoreName);
        }

        public static ITypedCache<string, UserSessionInfoDto> GetUserSessionInfoCache(this ICacheManager cacheManager)
        {
            return cacheManager.GetCache<string, UserSessionInfoDto>(UserSessionInfoCache.CacheStoreName);
        }
    }
}
