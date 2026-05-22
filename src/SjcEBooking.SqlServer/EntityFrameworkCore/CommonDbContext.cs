using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Abp.Auditing;
using Abp.EntityFrameworkCore;
using Abp.EntityHistory;
using Facade.Dapper.SqlServer;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.DomainService.Share.Auditing;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.SqlServer.EntityFrameworkCore
{

    public abstract class CommonDbContext<TSelf> : AbpDbContext
        where TSelf : CommonDbContext<TSelf>
    {

        public virtual DbSet<AUDIT_LOG> AuditLog { get; set; }
        /// <summary>
        /// Settings.
        /// </summary>
        public virtual DbSet<SYS_SETTING> SysSetting { get; set; }



        /// <summary>
        /// Entity changes.
        /// </summary>
        public virtual DbSet<EntityChange> EntityChanges { get; set; }

        /// <summary>
        /// Entity change sets.
        /// </summary>
        public virtual DbSet<EntityChangeSet> EntityChangeSets { get; set; }

        /// <summary>
        /// Entity property changes.
        /// </summary>
        public virtual DbSet<EntityPropertyChange> EntityPropertyChanges { get; set; }


        public IEntityHistoryHelper EntityHistoryHelper { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="options"></param>
        public CommonDbContext(DbContextOptions<TSelf> options)
            : base(options)
        {

        }
        public override int SaveChanges()
        {
            var changeSet = EntityHistoryHelper?.CreateEntityChangeSet(ChangeTracker.Entries().ToList());

            var result = base.SaveChanges();

            EntityHistoryHelper?.Save(changeSet);

            return result;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            var changeSet = EntityHistoryHelper?.CreateEntityChangeSet(ChangeTracker.Entries().ToList());

            var result = await base.SaveChangesAsync(cancellationToken);

            if (EntityHistoryHelper != null)
            {
                await EntityHistoryHelper.SaveAsync(changeSet);
            }

            return result;
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EntityChange>(b =>
            {
                var t_table_name = "log_entity_change";
                b.ToTable(t_table_name, a =>
                {
                    a.HasComment("entity change");
                });

                b.HasMany(p => p.PropertyChanges)
                    .WithOne()
                    .HasForeignKey(p => p.EntityChangeId);

                b.HasIndex(e => new { e.EntityChangeSetId });
                b.HasIndex(e => new { e.EntityTypeFullName, e.EntityId });
            });

            modelBuilder.Entity<EntityChangeSet>(b =>
            {
                var t_table_name = "log_entity_change_set";
                b.ToTable(t_table_name, a =>
                {
                    a.HasComment("entity change set");
                });

                b.HasMany(p => p.EntityChanges)
                    .WithOne()
                    .HasForeignKey(p => p.EntityChangeSetId);

                b.HasIndex(e => new { e.TenantId, e.UserId });
                b.HasIndex(e => new { e.TenantId, e.CreationTime });
                b.HasIndex(e => new { e.TenantId, e.Reason });
            });

            modelBuilder.Entity<EntityPropertyChange>(b =>
            {
                var t_table_name = "log_entity_property_change";
                b.ToTable(t_table_name, a =>
                {
                    a.HasComment("entity property change");
                });

                b.HasIndex(e => e.EntityChangeId);
            });

            modelBuilder.Entity<AUDIT_LOG>(b =>
            {
                var t_table_name = nameof(AUDIT_LOG).ToLower();
                b.ToTable(t_table_name, a =>
                {
                    a.HasComment("audit log");
                });

                b.HasIndex(e => new { e.TenantId, e.UserId });
                b.HasIndex(e => new { e.TenantId, e.ExecutionTime });
                b.HasIndex(e => new { e.TenantId, e.ExecutionDuration });
            });
            #region AuditLog.Set_MaxLengths

            modelBuilder.Entity<AUDIT_LOG>()
                .Property(e => e.ServiceName)
                .HasMaxLength(AUDIT_LOG.MaxServiceNameLength);

            modelBuilder.Entity<AUDIT_LOG>()
                .Property(e => e.MethodName)
                .HasMaxLength(AUDIT_LOG.MaxMethodNameLength);

            // modelBuilder.Entity<AUDIT_LOG>()
            //     .Property(e => e.Parameters)
            //     .HasMaxLength(AUDIT_LOG.MaxParametersLength);

            modelBuilder.Entity<AUDIT_LOG>()
                .Property(e => e.ClientIpAddress)
                .HasMaxLength(AUDIT_LOG.MaxClientIpAddressLength);

            modelBuilder.Entity<AUDIT_LOG>()
                .Property(e => e.ClientName)
                .HasMaxLength(AUDIT_LOG.MaxClientNameLength);

            modelBuilder.Entity<AUDIT_LOG>()
                .Property(e => e.BrowserInfo)
                .HasMaxLength(AUDIT_LOG.MaxBrowserInfoLength);

            modelBuilder.Entity<AUDIT_LOG>()
                .Property(e => e.ExceptionMessage)
                .HasMaxLength(AUDIT_LOG.MaxExceptionMessageLength);

            modelBuilder.Entity<AUDIT_LOG>()
                .Property(e => e.Exception)
                .HasMaxLength(AUDIT_LOG.MaxExceptionLength);

            // modelBuilder.Entity<AUDIT_LOG>()
            //     .Property(e => e.CustomData)
            //     .HasMaxLength(AUDIT_LOG.MaxCustomDataLength);

            #endregion

            modelBuilder.Entity<SYS_SETTING>(b =>
            {
                var t_table_name = nameof(SYS_SETTING).ToLower();
                b.ToTable(t_table_name, a =>
                {
                    a.HasComment("user setting");
                });

                b.HasIndex(e => new { e.TenantId, e.Name, e.UserId }).IsUnique();
                b.HasIndex(e => new { e.TenantId, e.Name });
            });
        }
    }

}