// using Abp.Dependency;
// using Abp.Events.Bus.Entities;
// using Abp.Events.Bus.Handlers;
// using Abp.Runtime.Caching;
// using SjcEBooking.Application.ApAppComboboxp.Dto;
// using SjcEBooking.DomainService.Share.Po;

// namespace SjcEBooking.Application.AppCombobox.Cache
// {
//     public static class AppCacheManagerExtensions
//     {
//         public const string AppComboboxConfig = "AppComboboxConfig";
//         public static ITypedCache<string, AppComboboxConfigDto> GetAppComboboxConfigCache(this ICacheManager cacheManager)
//         {
//             return cacheManager.GetCache<string, AppComboboxConfigDto>(AppComboboxConfig);
//         }
//     }

//     public class AppCacheManagerEventHandle :
//            IEventHandler<EntityChangedEventData<CURRENCY>>,
//            IEventHandler<EntityChangedEventData<PACKAGE_TYPE>>,
//        ITransientDependency
//     {
//         private readonly ICacheManager _cacheManager;
//         public AppCacheManagerEventHandle(ICacheManager cacheManager)
//         {
//             _cacheManager = cacheManager;
//         }
//         public void HandleEvent(EntityChangedEventData<CURRENCY> eventData)
//         {
//             var cache = _cacheManager.GetAppComboboxConfigCache();
//             cache.Clear();
//         }
//         public void HandleEvent(EntityChangedEventData<PACKAGE_TYPE> eventData)
//         {
//             var cache = _cacheManager.GetAppComboboxConfigCache();
//             cache.Clear();
//         }
//     }
// }
