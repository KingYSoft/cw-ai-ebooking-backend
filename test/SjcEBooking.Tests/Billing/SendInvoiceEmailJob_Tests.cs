#if false
using Shouldly;
using SjcEBooking.Application.Billing.Job;
using Xunit;

namespace SjcEBooking.Tests.Billing
{
    public class SendInvoiceEmailJob_Tests
    {
        [Fact]
        public void BuildSubject_Should_Format_Invoice_Subject()
        {
            var subject = SendInvoiceEmailJobFormatter.BuildSubject("INV-001", "AR", "SHP-001");

            subject.ShouldBe("[FirstCargo Freight] Invoice INV-001 / AR / SHP-001");
        }

        [Fact]
        public void BuildBody_Should_Format_Html_Email_With_Invoice_Details()
        {
            var body = SendInvoiceEmailJobFormatter.BuildBody(new SendInvoiceEmailJobEmailData
            {
                InvoiceNo = "INV-001",
                LedgerType = "AR",
                BillingParty = "BILLING <PARTY>",
                JobNo = "JOB-001",
                ShipmentNo = "SHP-001",
                InvoiceDate = "2026-05-01",
                DueDate = "2026-05-31",
                Currency = "USD",
                Amount = "123.45",
                Origin = "Shanghai",
                Destination = "Melbourne",
                Etd = "2026-05-02",
                Eta = "2026-05-18"
            });

            body.ShouldContain("<table");
            body.ShouldContain("<b>Invoice No.:</b>&nbsp;&nbsp;INV-001");
            body.ShouldContain("<b>Ledger Type:</b>&nbsp;&nbsp;AR");
            body.ShouldContain("<b>Billing Party:</b>&nbsp;&nbsp;BILLING &lt;PARTY&gt;");
            body.ShouldContain("<b>Job No.:</b>&nbsp;&nbsp;JOB-001");
            body.ShouldContain("<b>Shipment No.:</b>&nbsp;&nbsp;SHP-001");
            body.ShouldContain("<b>Invoice Date:</b>&nbsp;&nbsp;2026-05-01");
            body.ShouldContain("<b>Due Date:</b>&nbsp;&nbsp;2026-05-31");
            body.ShouldContain("<b>Currency:</b>&nbsp;&nbsp;USD");
            body.ShouldContain("<b>Amount:</b>&nbsp;&nbsp;123.45");
            body.ShouldContain("<p>Dear Team,</p>");
            body.ShouldContain("<p>Attached with Invoice for review.</p>");
            body.ShouldContain("<p>Best regards,</p>");
            body.ShouldContain("<p>FirstCargo Freight System Notification - Freight</p>");
            body.ShouldNotContain("BILLING <PARTY>");
        }

        [Theory]
        [InlineData(@"D:\webroot", "/files/pdf/202605/file.pdf", @"D:\webroot\files\pdf\202605\file.pdf")]
        [InlineData(@"D:\webroot", @"files\pdf\202605\file.pdf", @"D:\webroot\files\pdf\202605\file.pdf")]
        public void BuildAttachmentPath_Should_Combine_WebRoot_And_Output_Relative_Path(string webRootPath, string outputRelativePath, string expected)
        {
            var path = SendInvoiceEmailJobFormatter.BuildAttachmentPath(webRootPath, outputRelativePath);

            path.ShouldBe(expected);
        }
    }
}
#endif
