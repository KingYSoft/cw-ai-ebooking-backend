using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.Dependency;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Abp.EntityFrameworkCore;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Extensions;
using Abp.Runtime.Session;
using Abp.Timing;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.SqlServer.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// EF Core Repository base
    /// efcore 仓储基类
    /// </summary>
    /// <typeparam name="TEntity">Entity type</typeparam>
    /// <typeparam name="TPrimaryKey">Primary key type of the entity</typeparam>
    public class SqlServerEfCoreRepositoryBase<TEntity, TPrimaryKey> : EfCoreRepositoryBase<SjcEBookingSqlServerDbContext, TEntity, TPrimaryKey>
        where TEntity : class, IEntity<TPrimaryKey>
    {
        public IAbpSession AbpSession { get; set; }

        protected SqlServerEfCoreRepositoryBase(IDbContextProvider<SjcEBookingSqlServerDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
            AbpSession = NullAbpSession.Instance;
        }


        private string GetCurrentUserName()
        {
            if (!AbpSession.UserId.HasValue)
            {
                return null;
            }
            try
            {
                using (var aa = IocManager.Instance.ResolveAsDisposable<IDbContextProvider<SjcEBookingSqlServerDbContext>>())
                {
                    var dd = aa.Object.GetDbContext().EBookingSysUser
                        .AsNoTracking()
                        .FirstOrDefault(u => u.Id == AbpSession.UserId.Value);

                    if (dd != null)
                    {
                        return !string.IsNullOrWhiteSpace(dd.full_name)
                            ? dd.full_name
                            : (!string.IsNullOrWhiteSpace(dd.short_code)
                                ? dd.short_code : dd.login_name);
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch
            {

            }
            return null;
        }

        // Add your common methods for all repositories

        public override TEntity Insert(TEntity entity)
        {
            if (entity is IEntity<long>)
            {
                var record = entity.As<IEntity<long>>();
                record.Id = 0;
            }
            if (entity is IPk)
            {
                var record = entity.As<IPk>();
                if (string.IsNullOrWhiteSpace(record.pk))
                {
                    record.pk = Guid.NewGuid().ToString();
                }
            }
            if (entity is ICreateUser)
            {
                var record = entity.As<ICreateUser>();
                if (string.IsNullOrWhiteSpace(record.create_user))
                {
                    record.create_user = GetCurrentUserName();
                }
            }
            if (entity is ICreationAudited)
            {
                var record = entity.As<ICreationAudited>();
                record.CreatorUserId = AbpSession.UserId;
            }
            if (entity is IHasCreationTime)
            {
                var record = entity.As<IHasCreationTime>();
                record.CreationTime = Clock.Now;
            }
            return base.Insert(entity);
        }
        public override Task<TEntity> InsertAsync(TEntity entity)
        {
            if (entity is IEntity<long>)
            {
                var record = entity.As<IEntity<long>>();
                record.Id = 0;
            }
            if (entity is IPk)
            {
                var record = entity.As<IPk>();
                if (string.IsNullOrWhiteSpace(record.pk))
                {
                    record.pk = Guid.NewGuid().ToString();
                }
            }
            if (entity is ICreateUser)
            {
                var record = entity.As<ICreateUser>();
                if (string.IsNullOrWhiteSpace(record.create_user))
                {
                    record.create_user = GetCurrentUserName();
                }
            }
            if (entity is ICreationAudited)
            {
                var record = entity.As<ICreationAudited>();
                record.CreatorUserId = AbpSession.UserId;
            }
            if (entity is IHasCreationTime)
            {
                var record = entity.As<IHasCreationTime>();
                record.CreationTime = Clock.Now;
            }
            return base.InsertAsync(entity);
        }
        public override TEntity Update(TEntity entity)
        {
            if (entity is IPk)
            {
                var record = entity.As<IPk>();
                if (string.IsNullOrWhiteSpace(record.pk))
                {
                    record.pk = Guid.NewGuid().ToString();
                }
            }
            if (entity is ILastModifyUser)
            {
                var record = entity.As<ILastModifyUser>();
                if (string.IsNullOrWhiteSpace(record.last_modify_user))
                {
                    record.last_modify_user = GetCurrentUserName();
                }
            }
            if (entity is IModificationAudited)
            {
                var record = entity.As<IModificationAudited>();
                record.LastModifierUserId = AbpSession.UserId;
            }
            if (entity is IHasModificationTime)
            {
                var record = entity.As<IHasModificationTime>();
                record.LastModificationTime = Clock.Now;
            }
            return base.Update(entity);
        }
        public override Task<TEntity> UpdateAsync(TEntity entity)
        {
            if (entity is IPk)
            {
                var record = entity.As<IPk>();
                if (string.IsNullOrWhiteSpace(record.pk))
                {
                    record.pk = Guid.NewGuid().ToString();
                }
            }
            if (entity is ILastModifyUser)
            {
                var record = entity.As<ILastModifyUser>();
                if (string.IsNullOrWhiteSpace(record.last_modify_user))
                {
                    record.last_modify_user = GetCurrentUserName();
                }
            }
            if (entity is IModificationAudited)
            {
                var record = entity.As<IModificationAudited>();
                record.LastModifierUserId = AbpSession.UserId;
            }
            if (entity is IHasModificationTime)
            {
                var record = entity.As<IHasModificationTime>();
                record.LastModificationTime = Clock.Now;
            }
            return base.UpdateAsync(entity);
        }
    }
}
