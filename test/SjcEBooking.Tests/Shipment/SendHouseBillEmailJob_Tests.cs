#if false
using Shouldly;
using SjcEBooking.Application.Shipment.Job;
using Xunit;

namespace SjcEBooking.Tests.Shipment
{
    public class SendHouseBillEmailJob_Tests
    {
        [Fact]
        public void BuildSubject_Should_Format_House_Bill_Subject()
        {
            var subject = SendHouseBillEmailJobFormatter.BuildSubject("HBL-001", "WCG", "SHP-001");

            subject.ShouldBe("[FirstCargo Freight] HBL-001 / WCG / SHP-001");
        }

        [Fact]
        public void BuildBody_Should_Format_Html_Email_With_Details_Table()
        {
            var body = SendHouseBillEmailJobFormatter.BuildBody(new SendHouseBillEmailJobEmailData
            {
                ShipmentNo = "SHP-001",
                HouseBillNo = "HBL-001",
                Shipper = "SHIPPER <LTD>",
                Consignee = "CONSIGNEE LTD",
                Origin = "Shanghai",
                Destination = "Melbourne",
                Etd = "2026-05-01",
                Eta = "2026-05-18",
                ContainerNo = "CONT-001, CONT-002",
                Vessel = "VESSEL ONE",
                Voyage = "VOY-9"
            });

            body.ShouldContain("<table");
            body.ShouldContain("<td>Shipment No.</td><td>SHP-001</td>");
            body.ShouldContain("<td>House Bill No.</td><td>HBL-001</td>");
            body.ShouldContain("<td>Shipper</td><td>SHIPPER &lt;LTD&gt;</td>");
            body.ShouldContain("<td>Consignee</td><td>CONSIGNEE LTD</td>");
            body.ShouldContain("<td>Origin</td><td>Shanghai</td>");
            body.ShouldContain("<td>Destination</td><td>Melbourne</td>");
            body.ShouldContain("<td>ETD</td><td>2026-05-01</td>");
            body.ShouldContain("<td>ETA</td><td>2026-05-18</td>");
            body.ShouldContain("<td>Container No.</td><td>CONT-001, CONT-002</td>");
            body.ShouldContain("<td>Vessel</td><td>VESSEL ONE</td>");
            body.ShouldContain("<td>Voyage</td><td>VOY-9</td>");
            body.ShouldContain("<p>Dear Team,</p>");
            body.ShouldContain("<p>Attached with House Bill for review.</p>");
            body.ShouldContain("<p>Best regards,</p>");
            body.ShouldContain("<p>FirstCargo Freight System Notification - Freight</p>");
            body.ShouldNotContain("SHIPPER <LTD>");
        }

        [Fact]
        public void BuildContainerNo_Should_Use_Space_Separated_Distinct_Numbers()
        {
            var containerNo = SendHouseBillEmailJobFormatter.BuildContainerNo(new[] { " CONT-001 ", "", null, "CONT-002", "CONT-001" });

            containerNo.ShouldBe("CONT-001 CONT-002");
        }

        [Theory]
        [InlineData(@"D:\webroot", "/files/pdf/202605/file.pdf", @"D:\webroot\files\pdf\202605\file.pdf")]
        [InlineData(@"D:\webroot", @"files\pdf\202605\file.pdf", @"D:\webroot\files\pdf\202605\file.pdf")]
        public void BuildAttachmentPath_Should_Combine_WebRoot_And_Output_Relative_Path(string webRootPath, string outputRelativePath, string expected)
        {
            var path = SendHouseBillEmailJobFormatter.BuildAttachmentPath(webRootPath, outputRelativePath);

            path.ShouldBe(expected);
        }
    }
}
#endif
