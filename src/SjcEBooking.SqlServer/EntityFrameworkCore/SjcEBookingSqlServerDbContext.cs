using Microsoft.EntityFrameworkCore;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.SqlServer.EntityFrameworkCore
{
    // public class SjcEBookingSqlServerDbContext : SqlServerDbContext
    public class SjcEBookingSqlServerDbContext : CommonDbContext<SjcEBookingSqlServerDbContext>
    {
        // 配置 DbSet 自动注册 ef core IRepotory 

        public virtual DbSet<EBOOKING_SYS_USER> EBookingSysUser { get; set; }
        public virtual DbSet<SYS_USER_REFRESH_TOKEN> SysUserRefreshToken { get; set; }

        public SjcEBookingSqlServerDbContext(DbContextOptions<SjcEBookingSqlServerDbContext> options)
          : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            SjcEBookingSqlServerDbContextHelper.Build(builder);
        }
    }
}
