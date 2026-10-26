using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Net.Mail;
using System;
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
        private const string BookingSender = "noreply@sjclemenger.com";
        private static readonly string[] BookingCcRecipients =
        {
            "joseph.cheung@sjclemenger.com",
            "ct.huang@sjclemenger.com",
            "wallace.leung@sjclemenger.com",
        };
        private const string CustomerServiceEmail = "1st-horizon.notification.schsha@sjclemenger.com";
        private const string BookingVersion = "Version1";
        private readonly IEmailSender _emailSender;

        public SendEbookingStatusEmailJob(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public override async Task ExecuteAsync(SendEbookingStatusEmailJobArgs args)
        {
            try
            {
                args ??= new SendEbookingStatusEmailJobArgs();
                using var message = new MailMessage();
                message.To.Add(Recipient);
                if (string.Equals(args.action, "Submit", StringComparison.OrdinalIgnoreCase))
                {
                    message.From = new MailAddress(BookingSender);
                    foreach (var ccRecipient in BookingCcRecipients)
                    {
                        message.CC.Add(ccRecipient);
                    }
                }
                message.Subject = BuildSubject(args);
                message.Body = BuildBody(args);
                message.BodyEncoding = Encoding.UTF8;
                message.SubjectEncoding = Encoding.UTF8;
                message.IsBodyHtml = true;
                await _emailSender.SendAsync(message);
            }
            catch (System.Exception ex)
            {
                Logger.Error(ex.Message, ex);
            }
        }

        private static string BuildSubject(SendEbookingStatusEmailJobArgs data)
        {
            var language = NormalizeLanguage(data?.language);
            var isSiSubmit = string.Equals(data?.action, "SI Submit", StringComparison.OrdinalIgnoreCase);
            var status = language switch
            {
                "zh-Hans" => isSiSubmit ? "SI已提交" : "预订已提交",
                "zh-Hant" => isSiSubmit ? "SI已提交" : "訂艙已提交",
                _ => isSiSubmit ? "SI SUBMITTED" : "BOOKING SUBMITTED",
            };
            var sjRefLabel = language switch
            {
                "zh-Hans" => "SJ参考",
                "zh-Hant" => "SJ參考",
                _ => "SJ REF",
            };

            return $"{status} // {sjRefLabel} {FirstNonEmpty(data?.sj_ref, data?.booking_no, data?.ebooking_no)} // "
                + $"{FirstNonEmpty(data?.shipper)} // {FirstNonEmpty(data?.consignee)} // {FirstNonEmpty(data?.po_number)}";
        }

        private static string BuildBody(SendEbookingStatusEmailJobArgs data)
        {
            data ??= new SendEbookingStatusEmailJobArgs();
            var language = NormalizeLanguage(data.language);
            var isSiSubmit = string.Equals(data.action, "SI Submit", StringComparison.OrdinalIgnoreCase);
            var text = language switch
            {
                "zh-Hans" => new
                {
                    title = isSiSubmit ? "SI已提交" : "预订已提交",
                    greeting = "尊敬的客户，",
                    received = isSiSubmit ? "主题运输指示已收到。" : "主题预订请求已收到。",
                    tracking = "您可以登录我们的预订链接，以跟踪更新信息和状态。",
                    bookingLink = "预订链接",
                    sjRef = "SJ参考",
                    shipper = "发货人",
                    consignee = "收货人",
                    po = "采购订单",
                    pol = isSiSubmit ? "装货港" : "起运地",
                    pod = isSiSubmit ? "卸货港" : "目的地",
                    cargoReady = "货物备妥日期",
                    etd = "ETD",
                    eta = "ETA",
                    containers = isSiSubmit ? "集装箱数量及类型" : "集装箱类型及数量",
                    enquiries = "如有任何疑问，请随时联系我们的客户服务（电子邮件：{0}）。谢谢！",
                    generated = "此邮件由系统自动生成，请勿直接回复。",
                    regards = "此致",
                    signature = "SJF 上海办公室客户服务团队",
                },
                "zh-Hant" => new
                {
                    title = isSiSubmit ? "SI已提交" : "訂艙已提交",
                    greeting = "尊敬的客戶，",
                    received = isSiSubmit ? "主題運輸指示已收到。" : "主題訂艙請求已收到。",
                    tracking = "您可以登入我們的訂艙連結，以追蹤更新資訊和狀態。",
                    bookingLink = "訂艙連結",
                    sjRef = "SJ參考",
                    shipper = "發貨人",
                    consignee = "收貨人",
                    po = "採購訂單",
                    pol = isSiSubmit ? "裝貨港" : "起運地",
                    pod = isSiSubmit ? "卸貨港" : "目的地",
                    cargoReady = "貨物備妥日期",
                    etd = "ETD",
                    eta = "ETA",
                    containers = isSiSubmit ? "貨櫃數量及類型" : "貨櫃類型及數量",
                    enquiries = "如有任何疑問，請隨時聯絡我們的客戶服務（電子郵件：{0}）。謝謝！",
                    generated = "此郵件由系統自動產生，請勿直接回覆。",
                    regards = "此致",
                    signature = "SJF 上海辦公室客戶服務團隊",
                },
                _ => new
                {
                    title = isSiSubmit ? "SI SUBMITTED" : "BOOKING SUBMITTED",
                    greeting = "Dear Valuable Customer,",
                    received = isSiSubmit ? "The subject shipping instruction has been received." : "The subject booking request has been received.",
                    tracking = "You can login to our Booking Link for tracking the update information and status.",
                    bookingLink = "Booking Link",
                    sjRef = "SJ REF",
                    shipper = "SHIPPER",
                    consignee = "CONSIGNEE",
                    po = "PO",
                    pol = isSiSubmit ? "POL" : "ORIGIN",
                    pod = isSiSubmit ? "POD" : "DESTINATION",
                    cargoReady = "CARGO READY DATE",
                    etd = "ETD",
                    eta = "ETA",
                    containers = isSiSubmit ? "CONTAINER QUANTITY AND CONTAINER TYPE" : "CONTAINER TYPE & QTY",
                    enquiries = "If you have any enquiries, please do not hesitate to contact our customer service (e-mail: {0}). Thank you!",
                    generated = "This is a system generated email. Please do not reply it.",
                    regards = "Best Regards,",
                    signature = "SJF Shanghai Office Customer Services Team",
                },
            };

            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><body style=\"font-family:Arial,sans-serif;font-size:14px;color:#222;\">");
            sb.Append("<p>");
            sb.Append(HtmlEncode($"({text.title}) {BookingVersion}"));
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append(HtmlEncode(text.greeting));
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append(HtmlEncode(text.received));
            sb.Append("</p>");
            sb.Append("<p>");
            if (string.IsNullOrWhiteSpace(data.booking_link))
            {
                sb.Append(HtmlEncode(text.tracking));
            }
            else
            {
                var tracking = text.tracking.Replace(text.bookingLink, $"<a href=\"{HtmlEncode(data.booking_link)}\">{HtmlEncode(text.bookingLink)}</a>", StringComparison.Ordinal);
                sb.Append(tracking);
            }
            sb.Append("</p>");
            sb.Append("<table align=\"center\" border=\"1\" bordercolor=\"#4190de\" cellpadding=\"5\" cellspacing=\"0\" width=\"600\" bgcolor=\"#e9e9e9\" style=\"border-collapse:collapse;margin:20px 0;\">");
            AppendTitleRow(sb, text.title);
            AppendDataRow(sb, text.sjRef, FirstNonEmpty(data.sj_ref, data.booking_no, data.ebooking_no));
            AppendDataRow(sb, text.shipper, data.shipper);
            AppendDataRow(sb, text.consignee, data.consignee);
            AppendDataRow(sb, text.po, data.po_number);
            AppendDataRow(sb, text.pol, isSiSubmit ? data.port_of_loading : data.origin);
            AppendDataRow(sb, text.pod, isSiSubmit ? data.port_of_discharge : data.destination);
            AppendDataRow(sb, text.cargoReady, data.cargo_ready_date);
            if (!isSiSubmit)
            {
                AppendDataRow(sb, text.etd, data.etd);
                AppendDataRow(sb, text.eta, data.eta);
            }
            AppendDataRow(sb, text.containers, data.container_quantity_and_type);
            sb.Append("</table>");
            sb.Append("<p>");
            sb.Append(HtmlEncode(string.Format(text.enquiries, CustomerServiceEmail)));
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append(HtmlEncode(text.generated));
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append(HtmlEncode(text.regards));
            sb.Append("<br />");
            sb.Append(HtmlEncode(text.signature));
            sb.Append("</p></body></html>");
            return sb.ToString();
        }

        private static void AppendTitleRow(StringBuilder sb, string title)
        {
            sb.Append("<tr>");
            sb.Append("<th style=\"background-color: #4190de; height: 50px;color: #fff; font-size: 1.25rem\">");
            sb.Append("<b>");
            sb.Append(HtmlEncode(title));
            sb.Append("</b>");
            sb.Append("</th>");
            sb.Append("</tr>");
        }

        private static void AppendDataRow(StringBuilder sb, string label, string value)
        {
            sb.Append("<tr>");
            sb.Append("<td style=\"font-size: 0.875rem;\"><b>");
            sb.Append(HtmlEncode(label));
            sb.Append(":</b>&nbsp;&nbsp;");
            sb.Append(HtmlEncode(value));
            sb.Append("</td>");
            sb.Append("</tr>");
        }

        private static string NormalizeLanguage(string language)
        {
            return language?.Trim() switch
            {
                "zhHans" or "zh-Hans" or "zh-CN" => "zh-Hans",
                "zhHant" or "zh-Hant" or "zh-TW" => "zh-Hant",
                _ => "en",
            };
        }

        private static string FirstNonEmpty(params string[] values)
        {
            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }
            }

            return string.Empty;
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
