using Abp.Dependency;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Events.Bus.Entities;
using Abp.Events.Bus.Handlers;
using Abp.Runtime.Caching;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.SqlServer.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace InfinityPortal.DomainService.Authorization.User
{
    /// <summary>
    /// T_USER 实体 缓存清理 事件注册处理 
    /// </summary>
    public class MyUserPermissionCacheItemInvalidator :
        IEventHandler<EntityChangedEventData<EBOOKING_SYS_GROUP_PERMISSION_NAME>>,
        IEventHandler<EntityChangedEventData<EBOOKING_SYS_GROUP_USER>>,
        IEventHandler<EntityChangedEventData<EBOOKING_SYS_GROUP>>,
        IEventHandler<EntityChangedEventData<EBOOKING_SYS_USER>>,
        ITransientDependency
    {

        private readonly ICacheManager _cacheManager;
        private readonly IRepositoryService _repositoryService;
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        public MyUserPermissionCacheItemInvalidator(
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
            _cacheManager.GetUserPermissionCache().Clear();
        }

        public void HandleEvent(EntityChangedEventData<EBOOKING_SYS_GROUP> eventData)
        {
            _cacheManager.GetUserPermissionCache().Clear();
        }

        public void HandleEvent(EntityChangedEventData<EBOOKING_SYS_GROUP_USER> eventData)
        {
            _cacheManager.GetUserPermissionCache().Clear();
        }

        public void HandleEvent(EntityChangedEventData<EBOOKING_SYS_GROUP_PERMISSION_NAME> eventData)
        {
            _cacheManager.GetUserPermissionCache().Clear();
        }
    }
}
