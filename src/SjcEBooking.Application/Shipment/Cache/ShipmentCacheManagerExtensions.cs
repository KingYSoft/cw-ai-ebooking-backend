// using System.Collections.Generic;
// using Abp.Dependency;
// using Abp.Events.Bus.Entities;
// using Abp.Events.Bus.Handlers;
// using Abp.Runtime.Caching;
// using SjcEBooking.Application.App.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.DomainService.Share.Po;

// namespace SjcEBooking.Application.Shipment.Cache
// {
//     public static class ShipmentCacheManagerExtensions
//     {
//         public const string ShipmentQueryPortCode = "ShipmentQueryPortCode";
//         public static ITypedCache<string, List<RlPortCodeDtoOutput>> GetShipmentQueryPortCodeCache(this ICacheManager cacheManager)
//         {
//             return cacheManager.GetCache<string, List<RlPortCodeDtoOutput>>(ShipmentQueryPortCode);
//         }
//     }

//     public class ShipmentCacheManagerEventHandle :
//            IEventHandler<EntityChangedEventData<RL_PORT_CODE>>,
//            IEventHandler<EntityChangedEventData<COUNTRY>>,
//        ITransientDependency
//     {
//         private readonly ICacheManager _cacheManager;
//         public ShipmentCacheManagerEventHandle(ICacheManager cacheManager)
//         {
//             _cacheManager = cacheManager;
//         }
//         public void HandleEvent(EntityChangedEventData<RL_PORT_CODE> eventData)
//         {
//             var cache = _cacheManager.GetShipmentQueryPortCodeCache();
//             cache.Clear();
//         }
//         public void HandleEvent(EntityChangedEventData<COUNTRY> eventData)
//         {
//             var cache = _cacheManager.GetShipmentQueryPortCodeCache();
//             cache.Clear();
//         }
//     }
// }
