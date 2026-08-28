using Facade;
using SjcEBooking.Application.WhsOrder;
using Shouldly;
using System.Threading.Tasks;
using Xunit;

namespace SjcEBooking.Tests.WhsOrder
{
    public class WhsBookingImportNormalizeHelper_Tests
    {
        [Fact]
        public async Task NormalizeAsync_Should_Reject_Null_Order()
        {
            var helper = new WhsBookingImportNormalizeHelper(null);

            var exception = await Should.ThrowAsync<AppException>(
                () => helper.NormalizeAsync(null));

            exception.Message.ShouldBe("Order can not be null.");
        }
    }
}
