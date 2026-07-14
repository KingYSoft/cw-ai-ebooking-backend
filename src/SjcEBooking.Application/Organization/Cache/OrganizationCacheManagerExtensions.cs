using System.Collections.Generic;
using Abp.Dependency;
using Abp.Events.Bus.Entities;
using Abp.Events.Bus.Handlers;
using Abp.Runtime.Caching;
using SjcEBooking.Application.Organization.Dto;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.Organization.Cache
{
    public static class OrganizationCacheManagerExtensions
    {
        public const string OrganizationQueryOrgAddress = "Organization___OrganizationQueryOrgAddress";
        public const string OrganizationQueryCarrier = "Organization___QueryCarrier";
        public const string UserQueryOrgHeader = "User__UserQueryOrgHeader";
        public static ITypedCache<string, OrganizationQueryOrgAddressOutput> GetOrganizationQueryOrgAddressCache(this ICacheManager cacheManager)
        {
            return cacheManager.GetCache<string, OrganizationQueryOrgAddressOutput>(OrganizationQueryOrgAddress);
        }
        public static ITypedCache<string, UserQueryOrgHeaderOutput> GetUserQueryOrgHeaderOutputCache(this ICacheManager cacheManager)
        {
            return cacheManager.GetCache<string, UserQueryOrgHeaderOutput>(UserQueryOrgHeader);
        }
        public static ITypedCache<string, OrganizationQueryCarrierOutput> GetQueryCarrierCache(this ICacheManager cacheManager)
        {
            return cacheManager.GetCache<string, OrganizationQueryCarrierOutput>(OrganizationQueryCarrier);
        }
    }

    public class OrganizationCacheManagerEventHandle :
       IEventHandler<EntityChangedEventData<ORG_HEADER>>,
       IEventHandler<EntityChangedEventData<ORG_ADDRESS>>,
       IEventHandler<EntityChangedEventData<ORG_CONTACT>>,
       ITransientDependency
    {
        private readonly ICacheManager _cacheManager;
        public OrganizationCacheManagerEventHandle(ICacheManager cacheManager)
        {
            _cacheManager = cacheManager;
        }
        public void HandleEvent(EntityChangedEventData<ORG_HEADER> eventData)
        {
            var cache = _cacheManager.GetOrganizationQueryOrgAddressCache();
            cache.Clear();

            var cache2 = _cacheManager.GetQueryCarrierCache();
            cache2.Clear();

            var cache3 = _cacheManager.GetUserQueryOrgHeaderOutputCache();
            cache3.Clear();
        }
        public void HandleEvent(EntityChangedEventData<ORG_ADDRESS> eventData)
        {
            var cache = _cacheManager.GetOrganizationQueryOrgAddressCache();
            cache.Clear();
        }
        public void HandleEvent(EntityChangedEventData<ORG_CONTACT> eventData)
        {
            var cache = _cacheManager.GetOrganizationQueryOrgAddressCache();
            cache.Clear();
        }
    }
}
