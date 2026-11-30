using Microsoft.EntityFrameworkCore;
using SjcEBooking.DomainService.Share;
using System.Data.Common;

namespace SjcEBooking.SqlServer.EntityFrameworkCore
{
    public class SjcEBookingSqlServerDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<SjcEBookingSqlServerDbContext> builder, string _)
        {
            builder.UseSqlServer(SjcEBookingConsts.DefaultConnectionString);
        }

        public static void Configure(DbContextOptionsBuilder<SjcEBookingSqlServerDbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(connection);
        }
    }
}
