using Shouldly;
using SjcEBooking.Web.Core.Authentication;
using Xunit;

namespace SjcEBooking.Tests.Authentication
{
    public class AuthConfigurer_Tests
    {
        [Theory]
        [InlineData("/signalr")]
        [InlineData("/signalr/negotiate")]
        [InlineData("/api/edit-lock/release-beacon")]
        public void ShouldReadQueryStringTokenPath_Should_Allow_SignalR_And_EditLockBeacon(string path)
        {
            AuthConfigurer.ShouldReadQueryStringTokenPath(path).ShouldBeTrue();
        }

        [Theory]
        [InlineData("")]
        [InlineData("/api/edit-lock/release")]
        [InlineData("/api/booking/update")]
        public void ShouldReadQueryStringTokenPath_Should_Ignore_Normal_Api_Paths(string path)
        {
            AuthConfigurer.ShouldReadQueryStringTokenPath(path).ShouldBeFalse();
        }
    }
}
