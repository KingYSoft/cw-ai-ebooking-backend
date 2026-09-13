using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Facade;
using Moq;
using SjcEBooking.Application.Booking;
using SjcEBooking.DomainService.Share;
using Xunit;

namespace SjcEBooking.Tests.Booking
{
    public class FreightBookingImportClientTests
    {
        [Theory]
        [InlineData("{\"success\":false,\"msg\":\"Shipment missing\"}")]
        [InlineData("{\"success\":true,\"data\":{\"ebookings\":[]}}")]
        [InlineData("{\"success\":true,\"data\":{\"ebookings\":[{\"success\":false}]}}")]
        public async Task Http200WithRejectedOrMissingAcknowledgementMustFail(string response)
        {
            using var http = new HttpClient(new ResponseHandler(response));
            var config = new Mock<IFacadeConfiguration>();
            config.SetupGet(x => x.FreightImportEdiJsonUrl).Returns("http://localhost/import");
            var client = new FreightBookingImportClient(http, config.Object);
            await Assert.ThrowsAsync<AppException>(() => client.ImportAsync(new { ebookings = new[] { new { ebooking_number = "TEST" } } }));
        }

        [Fact]
        public async Task AcceptedEbookingAcknowledgementSucceeds()
        {
            using var http = new HttpClient(new ResponseHandler("{\"success\":true,\"data\":{\"ebookings\":[{\"success\":true}]}}"));
            var config = new Mock<IFacadeConfiguration>();
            config.SetupGet(x => x.FreightImportEdiJsonUrl).Returns("http://localhost/import");
            var client = new FreightBookingImportClient(http, config.Object);
            var result = await client.ImportAsync(new { ebookings = new[] { new { ebooking_number = "TEST" } } });
            Assert.True(result.GetProperty("success").GetBoolean());
        }

        [Theory]
        [InlineData("SI_Submit")]
        [InlineData("Release")]
        public async Task SiSubmissionMustReceiveCompletionAcknowledgement(string status)
        {
            using var http = new HttpClient(new ResponseHandler("{\"success\":true,\"data\":{\"ebookings\":[{\"success\":true,\"bkg_status\":\"" + status + "\"}]}}"));
            var config = new Mock<IFacadeConfiguration>();
            config.SetupGet(x => x.FreightImportEdiJsonUrl).Returns("http://localhost/import");
            var client = new FreightBookingImportClient(http, config.Object);
            await Assert.ThrowsAsync<AppException>(() => client.ImportAsync(new { }, "Booking Completed"));
        }

        private sealed class ResponseHandler : HttpMessageHandler
        {
            private readonly string _response;
            public ResponseHandler(string response) { _response = response; }
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(_response) });
        }
    }
}
