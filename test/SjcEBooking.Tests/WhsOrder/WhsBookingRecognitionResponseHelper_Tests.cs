using SjcEBooking.Application.WhsOrder;
using Shouldly;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SjcEBooking.Tests.WhsOrder
{
    public class WhsBookingRecognitionResponseHelper_Tests
    {
        [Fact]
        public async Task MapBookingRecognitionResponseAsync_Should_Return_Empty_Orders_When_Response_Has_No_Orders()
        {
            var helper = new WhsBookingRecognitionResponseHelper(null, null);

            var result = await helper.MapBookingRecognitionResponseAsync(
                "{\"orders\":[]}",
                CancellationToken.None);

            result.orders.ShouldNotBeNull();
            result.orders.Count.ShouldBe(0);
        }
    }
}
