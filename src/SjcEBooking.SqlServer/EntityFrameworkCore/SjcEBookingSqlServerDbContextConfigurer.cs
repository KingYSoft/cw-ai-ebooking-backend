using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace SjcEBooking.SqlServer.EntityFrameworkCore
{
    public class SjcEBookingSqlServerDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<SjcEBookingSqlServerDbContext> builder, string connectionString)
        {
            builder.UseSqlServer(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<SjcEBookingSqlServerDbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(connection);
        }
    }
}
