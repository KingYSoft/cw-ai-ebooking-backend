// using Abp.Dependency;
// using Abp.Events.Bus.Entities;
// using Abp.Events.Bus.Handlers;
// using Abp.Runtime.Caching;
// using SjcEBooking.Application.Dictionary.Dto;
// using SjcEBooking.Application.PackageType.Dto;
// using SjcEBooking.DomainService.Share.Po;

// namespace SjcEBooking.Application.PackageType.Cache
// {
//     public static class PackageTypeCacheManagerExtensions
//     {
//         public const string PackageTypeQueryList = "PackageTypeCache___QueryList";
//         public static ITypedCache<string, PackageTypeQueryListOutput> GetPackageTypeQueryListCache(this ICacheManager cacheManager)
//         {
//             return cacheManager.GetCache<string, PackageTypeQueryListOutput>(PackageTypeQueryList);
//         }
//     }

//     public class PackageTypeCacheManagerEventHandle :
//            IEventHandler<EntityChangedEventData<PACKAGE_TYPE>>,
//        ITransientDependency
//     {
//         private readonly ICacheManager _cacheManager;
//         public PackageTypeCacheManagerEventHandle(ICacheManager cacheManager)
//         {
//             _cacheManager = cacheManager;
//         }
//         public void HandleEvent(EntityChangedEventData<PACKAGE_TYPE> eventData)
//         {
//             var cache = _cacheManager.GetPackageTypeQueryListCache();
//             cache.Clear();
//         }
//     }
// }
