using Facade.Core.Configuration;
using SjcEBooking.DomainService.Share;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SjcEBooking.SqlServer.EntityFrameworkCore
{
    public class SjcEBookingSqlServerDbContextFactory : IDesignTimeDbContextFactory<SjcEBookingSqlServerDbContext>
    {
        public SjcEBookingSqlServerDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<SjcEBookingSqlServerDbContext>();
            var configuration = ConfigurationHelper.BuildConfiguration(new FacadeConfigurationBuilderOptions()
            {
                BasePath = WebContentDirectoryFinder.CalculateContentRootFolder(),
                EnvironmentName = "Development"
            });
            System.Console.WriteLine(configuration.GetConnectionString(SjcEBookingConsts.ConnectionStringName));

            SjcEBookingSqlServerDbContextConfigurer.Configure(builder, configuration.GetConnectionString(SjcEBookingConsts.ConnectionStringName));

            return new SjcEBookingSqlServerDbContext(builder.Options);
        }
    }
}
