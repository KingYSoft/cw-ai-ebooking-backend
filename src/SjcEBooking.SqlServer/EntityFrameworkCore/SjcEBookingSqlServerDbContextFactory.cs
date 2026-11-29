using SjcEBooking.DomainService.Share;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SjcEBooking.SqlServer.EntityFrameworkCore
{
    public class SjcEBookingSqlServerDbContextFactory : IDesignTimeDbContextFactory<SjcEBookingSqlServerDbContext>
    {
        public SjcEBookingSqlServerDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<SjcEBookingSqlServerDbContext>();
            SjcEBookingSqlServerDbContextConfigurer.Configure(builder, SjcEBookingConsts.DefaultConnectionString);

            return new SjcEBookingSqlServerDbContext(builder.Options);
        }
    }
}
