using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Net.Mail;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Booking.Job
{
    /// <summary>
    /// 在 eBooking 成功同步 SJC 后发送 Submit 或 SI Submit 通知。
    /// </summary>
    public class SendEbookingStatusEmailJob : AsyncBackgroundJob<SendEbookingStatusEmailJobArgs>, ITransientDependency
    {
        private const string Recipient = "helpdesk@sjclemenger.com";
        private readonly IEmailSender _emailSender;

        public SendEbookingStatusEmailJob(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public override async Task ExecuteAsync(SendEbookingStatusEmailJobArgs args)
        {
            args ??= new SendEbookingStatusEmailJobArgs();
            using var message = new MailMessage();
            message.To.Add(Recipient);
            message.Subject = $"[SJC eBooking] {args.action} - {args.ebooking_no}";
            message.Body = BuildBody(args);
            message.BodyEncoding = Encoding.UTF8;
            message.SubjectEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            await _emailSender.SendAsync(message);
        }

        private static string BuildBody(SendEbookingStatusEmailJobArgs data)
        {
            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><body style=\"font-family:Arial,sans-serif;font-size:14px;color:#222;\">");
            sb.Append("<p>Dear Team,</p>");
            sb.Append("<p>An eBooking has been successfully synchronized to SJC.</p>");
            sb.Append("<table align=\"center\" border=\"1\" bordercolor=\"#4190de\" cellpadding=\"5\" cellspacing=\"0\" width=\"600\" bgcolor=\"#e9e9e9\" style=\"border-collapse:collapse;margin:20px 0;\">");
            AppendTitleRow(sb, $"eBooking {data.ebooking_no}");
            AppendRow(sb, "Action", data.action);
            AppendRow(sb, "eBooking No.", data.ebooking_no);
            AppendRow(sb, "Booking No.", data.booking_no);
            AppendRow(sb, "Job No.", data.job_no);
            AppendRow(sb, "Shipment No.", data.shipment_no);
            AppendRow(sb, "Shipper", data.shipper);
            AppendRow(sb, "Consignee", data.consignee);
            AppendRow(sb, "Origin", data.origin);
            AppendRow(sb, "Destination", data.destination);
            AppendRow(sb, "ETD", data.etd);
            AppendRow(sb, "ETA", data.eta);
            sb.Append("</table><p>Best regards,</p><p>FirstCargo Freight System Notification</p></body></html>");
            return sb.ToString();
        }

        private static void AppendTitleRow(StringBuilder sb, string value)
        {
            sb.Append("<tr><th style=\"background-color:#4190de;height:50px;color:#fff;font-size:1.25rem\">");
            sb.Append(HtmlEncode(value));
            sb.Append("</th></tr>");
        }

        private static void AppendRow(StringBuilder sb, string label, string value)
        {
            sb.Append("<tr><td style=\"font-size:0.875rem;\"><b>");
            sb.Append(HtmlEncode(label));
            sb.Append(":</b>&nbsp;&nbsp;");
            sb.Append(HtmlEncode(value));
            sb.Append("</td></tr>");
        }

        private static string HtmlEncode(string value)
        {
            return (value ?? string.Empty)
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#39;");
        }
    }
}
