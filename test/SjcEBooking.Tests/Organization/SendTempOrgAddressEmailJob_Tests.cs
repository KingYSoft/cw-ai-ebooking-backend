using Shouldly;
using SjcEBooking.Application.Organization.Job;
using Xunit;

namespace SjcEBooking.Tests.Organization
{
    public class SendTempOrgAddressEmailJob_Tests
    {
        [Fact]
        public void BuildSubject_Should_Format_Temporary_Org_Address_Subject()
        {
            var subject = SendTempOrgAddressEmailJobFormatter.BuildSubject("TMP00000042");

            subject.ShouldBe("[FirstCargo Freight] Temporary Organization Address Created - TMP00000042");
        }

        [Fact]
        public void BuildBody_Should_Format_Html_Email_With_Address_Details()
        {
            var body = SendTempOrgAddressEmailJobFormatter.BuildBody(new SendTempOrgAddressEmailJobEmailData
            {
                OrgCode = "TMP00000042",
                CompanyName = "Acme <Logistics>",
                AddressType = "SHIPPER",
                Address1 = "Level 1 & 2",
                Address2 = "Dock \"A\"",
                Address3 = "Gate 'West'",
                City = "Melbourne",
                State = "VIC",
                PostalCode = "3000",
                CountryCode = "AU",
                Contact = "Jane Doe",
                Phone = "03 9999 0000",
                Fax = "03 9999 0001",
                Mobile = "0400 000 000",
                Email = "jane@example.com",
                PortCode = "AUMEL"
            });

            body.ShouldContain("<table");
            body.ShouldContain("<b>Temporary Code:</b>&nbsp;&nbsp;TMP00000042");
            body.ShouldContain("<b>Company Name:</b>&nbsp;&nbsp;Acme &lt;Logistics&gt;");
            body.ShouldContain("<b>Address 1:</b>&nbsp;&nbsp;Level 1 &amp; 2");
            body.ShouldContain("<b>Address 2:</b>&nbsp;&nbsp;Dock &quot;A&quot;");
            body.ShouldContain("<b>Address 3:</b>&nbsp;&nbsp;Gate &#39;West&#39;");
            body.ShouldContain("<b>City:</b>&nbsp;&nbsp;Melbourne");
            body.ShouldContain("<b>State:</b>&nbsp;&nbsp;VIC");
            body.ShouldContain("<b>Postal Code:</b>&nbsp;&nbsp;3000");
            body.ShouldContain("<b>Country Code:</b>&nbsp;&nbsp;AU");
            body.ShouldContain("<b>Contact:</b>&nbsp;&nbsp;Jane Doe");
            body.ShouldContain("<b>Phone:</b>&nbsp;&nbsp;03 9999 0000");
            body.ShouldContain("<b>Fax:</b>&nbsp;&nbsp;03 9999 0001");
            body.ShouldContain("<b>Mobile:</b>&nbsp;&nbsp;0400 000 000");
            body.ShouldContain("<b>Email:</b>&nbsp;&nbsp;jane@example.com");
            body.ShouldContain("<b>Port Code:</b>&nbsp;&nbsp;AUMEL");
            body.ShouldContain("<p>Dear Team,</p>");
            body.ShouldContain("<p>A temporary organization address has been created.</p>");
            body.ShouldContain("<p>FirstCargo Freight System Notification - Organization</p>");
            body.ShouldNotContain("Address Type");
            body.ShouldNotContain("SHIPPER");
            body.ShouldNotContain("Acme <Logistics>");
        }
    }
}
