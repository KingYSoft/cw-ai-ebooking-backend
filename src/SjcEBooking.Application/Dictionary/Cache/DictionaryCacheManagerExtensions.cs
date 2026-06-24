// using Abp.Dependency;
// using Abp.Events.Bus.Entities;
// using Abp.Events.Bus.Handlers;
// using Abp.Runtime.Caching;
// using SjcEBooking.Application.Dictionary.Dto;
// using SjcEBooking.DomainService.Share.Po;

// namespace SjcEBooking.Application.Dictionary.Cache
// {
//     public static class DictionaryCacheManagerExtensions
//     {
//         public const string QueryContainerTypeList = "DictionaryCache___QueryContainerTypeList";
//         public static ITypedCache<string, DictionaryQueryContainerTypeListOutput> GetQueryContainerTypeListCache(this ICacheManager cacheManager)
//         {
//             return cacheManager.GetCache<string, DictionaryQueryContainerTypeListOutput>(QueryContainerTypeList);
//         }
//     }

//     public class DictionaryCacheManagerEventHandle :
//            IEventHandler<EntityChangedEventData<CONTAINER_TYPE>>,
//            IEventHandler<EntityChangedEventData<PACKAGE_TYPE>>,
//        ITransientDependency
//     {
//         private readonly ICacheManager _cacheManager;
//         public DictionaryCacheManagerEventHandle(ICacheManager cacheManager)
//         {
//             _cacheManager = cacheManager;
//         }
//         public void HandleEvent(EntityChangedEventData<CONTAINER_TYPE> eventData)
//         {
//             var cache = _cacheManager.GetQueryContainerTypeListCache();
//             cache.Clear();
//         }
//         public void HandleEvent(EntityChangedEventData<PACKAGE_TYPE> eventData)
//         {
//             var cache = _cacheManager.GetQueryContainerTypeListCache();
//             cache.Clear();
//         }
//     }
// }
