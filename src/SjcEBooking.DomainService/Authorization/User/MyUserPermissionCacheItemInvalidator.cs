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
        IEventHandler<EntityChangedEventData<SYS_GROUP_PERMISSION_NAME>>,
        IEventHandler<EntityChangedEventData<SYS_GROUP_PERMISSION>>,
        IEventHandler<EntityChangedEventData<SYS_GROUP_USER>>,
        IEventHandler<EntityChangedEventData<SYS_GROUP>>,
        IEventHandler<EntityChangedEventData<SYS_USER>>,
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

        public void HandleEvent(EntityChangedEventData<SYS_USER> eventData)
        {
            var cacheKey = eventData.Entity.Id + "@" + SjcEBookingConsts.TenantId;
            _cacheManager.GetUserPermissionCache().Remove(cacheKey);
        }

        public void HandleEvent(EntityChangedEventData<SYS_GROUP> eventData)
        {
            var userIds = _appSqlServerRepository.QueryAsync<long>(@"
SELECT t.id
from [dbo].[sys_user] t
where 1= 1
    and exists(select 1
    from [dbo].[sys_group_user] t2
    where t2.user_pk = t.pk
        AND t2.group_pk = @group_pk)
", new { group_pk = eventData.Entity.pk }).GetAwaiter().GetResult();

            foreach (var userId in userIds)
            {
                var cacheKey = userId + "@" + SjcEBookingConsts.TenantId;
                _cacheManager.GetUserPermissionCache().Remove(cacheKey);
            }
        }

        public void HandleEvent(EntityChangedEventData<SYS_GROUP_USER> eventData)
        {
            var userIds = _appSqlServerRepository.QueryAsync<long>(@"
SELECT t.id
from [dbo].[sys_user] t
where 1= 1
    and exists(select 1
    from [dbo].[sys_group_user] t2
    where t2.user_pk = t.pk
        AND t2.group_pk = @group_pk)
", new { group_pk = eventData.Entity.group_pk }).GetAwaiter().GetResult();
            foreach (var userId in userIds)
            {
                var cacheKey = userId + "@" + SjcEBookingConsts.TenantId;
                _cacheManager.GetUserPermissionCache().Remove(cacheKey);
            }
        }

        public void HandleEvent(EntityChangedEventData<SYS_GROUP_PERMISSION> eventData)
        {
            var userIds = _appSqlServerRepository.QueryAsync<long>(@"
SELECT t.id
from [dbo].[sys_user] t
where 1= 1
    and exists(select 1
    from [dbo].[sys_group_user] t2
    where t2.user_pk = t.pk
        AND t2.group_pk = @group_pk)
", new { group_pk = eventData.Entity.group_pk }).GetAwaiter().GetResult();

            foreach (var userId in userIds)
            {
                var cacheKey = userId + "@" + SjcEBookingConsts.TenantId;
                _cacheManager.GetUserPermissionCache().Remove(cacheKey);
            }

        }

        public void HandleEvent(EntityChangedEventData<SYS_GROUP_PERMISSION_NAME> eventData)
        {
            var userIds = _appSqlServerRepository.QueryAsync<long>(@"
SELECT t.id
from [dbo].[sys_user] t
where 1= 1
    and exists(select 1
    from [dbo].[sys_group_user] t2
    where t2.user_pk = t.pk
        AND exists(select 1
        from [dbo].[sys_group_permission] t3
        where t3.group_pk = t2.group_pk
            and t3.pk = @group_permission_pk
    ))
", new { group_permission_pk = eventData.Entity.group_permission_pk }).GetAwaiter().GetResult();

            foreach (var userId in userIds)
            {
                var cacheKey = userId + "@" + SjcEBookingConsts.TenantId;
                _cacheManager.GetUserPermissionCache().Remove(cacheKey);
            }
        }
    }
}
