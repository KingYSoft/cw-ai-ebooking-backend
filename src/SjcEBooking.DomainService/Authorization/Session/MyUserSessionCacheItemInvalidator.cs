using Abp.Dependency;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Events.Bus.Entities;
using Abp.Events.Bus.Handlers;
using Abp.Runtime.Caching;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.SqlServer.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace InfinityPortal.DomainService.Authorization.Session
{
    /// <summary>
    /// T_USER 实体 缓存清理 事件注册处理 
    /// </summary>
    public class MyUserSessionCacheItemInvalidator :
        IEventHandler<EntityChangedEventData<ORG_HEADER>>,
        IEventHandler<EntityChangedEventData<EBOOKING_SYS_USER>>,
        IEventHandler<EntityChangedEventData<EBOOKING_SYS_USER_PARTY_GROUP>>,
        IEventHandler<EntityChangedEventData<EBOOKING_SYS_USER_WAREHOUSE>>,
        IEventHandler<EntityChangedEventData<EBOOKING_PARTY_GROUP>>,
        IEventHandler<EntityChangedEventData<EBOOKING_PARTY_GROUP_ORG>>,
        ITransientDependency
    {

        private readonly ICacheManager _cacheManager;
        private readonly IRepositoryService _repositoryService;
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        public MyUserSessionCacheItemInvalidator(
            ICacheManager cacheManager,
            IRepositoryService repositoryService,
            IAppSqlServerRepository appSqlServerRepository)
        {
            _cacheManager = cacheManager;
            _repositoryService = repositoryService;
            _appSqlServerRepository = appSqlServerRepository;
        }

        public void HandleEvent(EntityChangedEventData<EBOOKING_SYS_USER> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }

        public void HandleEvent(EntityChangedEventData<ORG_HEADER> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }
        public void HandleEvent(EntityChangedEventData<EBOOKING_SYS_USER_PARTY_GROUP> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }
        public void HandleEvent(EntityChangedEventData<EBOOKING_PARTY_GROUP> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }
        public void HandleEvent(EntityChangedEventData<EBOOKING_PARTY_GROUP_ORG> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }
        public void HandleEvent(EntityChangedEventData<EBOOKING_SYS_USER_WAREHOUSE> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }

    }
}
