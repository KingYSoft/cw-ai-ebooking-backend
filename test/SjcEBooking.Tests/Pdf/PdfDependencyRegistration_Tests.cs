using Shouldly;
using SjcEBooking.Application.Pdf;
using SjcEBooking.Application.Pdf.Internal;
using Xunit;

namespace SjcEBooking.Tests.Pdf
{
    public class PdfDependencyRegistration_Tests : SjcEBookingTestBase
    {
        [Fact]
        public void Resolve_Should_Succeed_For_Pdf_Application_And_Internal_Services()
        {
            Resolve<PdfApplication>().ShouldNotBeNull();
            Resolve<PdfTemplateResolverService>().ShouldNotBeNull();
            Resolve<PdfArtifactPathService>().ShouldNotBeNull();
            Resolve<PdfRenderTaskService>().ShouldNotBeNull();
            Resolve<PdfHtmlRenderer>().ShouldNotBeNull();
            Resolve<PdfGenerator>().ShouldNotBeNull();
            Resolve<IPlaywrightBrowserProvider>().ShouldNotBeNull();
        }
    }
}
