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
        IEventHandler<EntityChangedEventData<SYS_DEPT>>,
        IEventHandler<EntityChangedEventData<SYS_BRANCH>>,
        IEventHandler<EntityChangedEventData<SYS_COMPANY>>,
        IEventHandler<EntityChangedEventData<SYS_USER>>,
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

        public void HandleEvent(EntityChangedEventData<SYS_USER> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }

        public void HandleEvent(EntityChangedEventData<SYS_DEPT> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }

        public void HandleEvent(EntityChangedEventData<SYS_BRANCH> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }

        public void HandleEvent(EntityChangedEventData<SYS_COMPANY> eventData)
        {
            _cacheManager.GetUserSessionInfoCache().Clear();
        }
    }
}
