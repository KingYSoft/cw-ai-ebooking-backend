using SjcEBooking.Application.Health;
using System.Threading.Tasks;
using Xunit;
namespace SjcEBooking.Tests.Health
{
    public class HealthApplication_Tests : SjcEBookingTestBase
    {
        private readonly IHealthApplication _healthApplication;
        public HealthApplication_Tests()
        {
            _healthApplication = Resolve<IHealthApplication>();
        }

        [Fact]
        public async Task Check_Test()
        {
            // Act
            var output = await _healthApplication.Check();

            // Assert
            // output.ShouldNotBeNull();
        }
    }
}
