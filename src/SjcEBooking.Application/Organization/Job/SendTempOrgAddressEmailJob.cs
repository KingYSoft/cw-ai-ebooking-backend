using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Extensions;
using Abp.Net.Mail;
using Facade;
using SjcEBooking.DomainService.Share;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Organization.Job
{
    public class SendTempOrgAddressEmailJob : AsyncBackgroundJob<SendTempOrgAddressEmailJobArgs>, ITransientDependency
    {
        private readonly IFacadeConfiguration _facadeConfiguration;
        private readonly IEmailSender _emailSender;

        public SendTempOrgAddressEmailJob(IEmailSender emailSender, IFacadeConfiguration facadeConfiguration)
        {
            _emailSender = emailSender;
            _facadeConfiguration = facadeConfiguration;
        }

        public override async Task ExecuteAsync(SendTempOrgAddressEmailJobArgs args)
        {
            if (args == null || args.org_code.IsNullOrWhiteSpace())
            {
                throw new AppException("org_code is required.");
            }

            var emailData = SendTempOrgAddressEmailJobEmailData.FromArgs(args);
            using (var message = new MailMessage())
            {
                if (_facadeConfiguration.IsDevelopment)
                {
                    message.To.Add("bb3803209@126.com");
                    message.CC.Add("helpdesk@sjclemenger.com");
                }
                else
                {
                    message.To.Add("wallace.leung@sjclemenger.com");
                    message.To.Add("sammy.ng@sjclemenger.com");
                    message.To.Add("joseph.cheung@sjclemenger.com");
                    message.To.Add("ct.huang@sjclemenger.com");
                    message.To.Add("helpdesk@sjclemenger.com");
                    message.CC.Add("helpdesk@sjclemenger.com");
                }

                message.Subject = SendTempOrgAddressEmailJobFormatter.BuildSubject(emailData.OrgCode);
                message.Body = SendTempOrgAddressEmailJobFormatter.BuildBody(emailData);
                message.BodyEncoding = Encoding.UTF8;
                message.SubjectEncoding = Encoding.UTF8;
                message.IsBodyHtml = true;

                await _emailSender.SendAsync(message);
            }
        }
    }

    public static class SendTempOrgAddressEmailJobFormatter
    {
        public static string BuildSubject(string orgCode)
        {
            return $"[FirstCargo Freight] Temporary Organization Address Created - {orgCode ?? string.Empty}";
        }

        public static string BuildBody(SendTempOrgAddressEmailJobEmailData data)
        {
            data ??= new SendTempOrgAddressEmailJobEmailData();

            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><body style=\"font-family:Arial,sans-serif;font-size:14px;color:#222;\">");
            sb.Append("<p>Dear Team,</p>");
            sb.Append("<p>A temporary organization address has been created.</p>");
            sb.Append("<table align=\"center\" border=\"1\" bordercolor=\"#4190de\" cellpadding=\"5\" cellspacing=\"0\" width=\"600\" bgcolor=\"#e9e9e9\" style=\"border-collapse:collapse;margin:20px 0;\">");
            AppendTitleRow(sb, data.CompanyName);
            AppendRow(sb, "Temporary Code", data.OrgCode);
            AppendRow(sb, "Company Name", data.CompanyName);
            AppendRow(sb, "Address 1", data.Address1);
            AppendRow(sb, "Address 2", data.Address2);
            AppendRow(sb, "Address 3", data.Address3);
            AppendRow(sb, "City", data.City);
            AppendRow(sb, "State", data.State);
            AppendRow(sb, "Postal Code", data.PostalCode);
            AppendRow(sb, "Country Code", data.CountryCode);
            AppendRow(sb, "Contact", data.Contact);
            AppendRow(sb, "Phone", data.Phone);
            AppendRow(sb, "Fax", data.Fax);
            AppendRow(sb, "Mobile", data.Mobile);
            AppendRow(sb, "Email", data.Email);
            AppendRow(sb, "Port Code", data.PortCode);
            sb.Append("</table>");
            sb.Append("<p>Best regards,</p>");
            sb.Append("<p>FirstCargo Freight System Notification - Organization</p>");
            sb.Append("</body></html>");
            return sb.ToString();
        }

        private static void AppendTitleRow(StringBuilder sb, string companyName)
        {
            sb.Append("<tr>");
            sb.Append("<th style=\"background-color: #4190de; height: 50px;color: #fff; font-size: 1.25rem\">");
            sb.Append("<b>");
            sb.Append($"Temporary Organization Address - {HtmlEncode(companyName)}");
            sb.Append("</b>");
            sb.Append("</th>");
            sb.Append("</tr>");
        }

        private static void AppendRow(StringBuilder sb, string label, string value)
        {
            sb.Append("<tr>");
            sb.Append($"<td style=\"font-size: 0.875rem;\"><b>{HtmlEncode(label)}:</b>&nbsp;&nbsp;{HtmlEncode(value)}</td>");
            sb.Append("</tr>");
        }

        private static string HtmlEncode(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#39;");
        }
    }

    public class SendTempOrgAddressEmailJobEmailData
    {
        public string OrgCode { get; set; }
        public string CompanyName { get; set; }
        public string AddressType { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
        public string Contact { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string PortCode { get; set; }

        public static SendTempOrgAddressEmailJobEmailData FromArgs(SendTempOrgAddressEmailJobArgs args)
        {
            args ??= new SendTempOrgAddressEmailJobArgs();

            return new SendTempOrgAddressEmailJobEmailData
            {
                OrgCode = args.org_code,
                CompanyName = args.company_name,
                AddressType = args.address_type,
                Address1 = args.address1,
                Address2 = args.address2,
                Address3 = args.address3,
                City = args.city,
                State = args.state,
                PostalCode = args.postal_code,
                CountryCode = args.country_code,
                Contact = args.contact,
                Phone = args.phone,
                Fax = args.fax,
                Mobile = args.mobile,
                Email = args.email,
                PortCode = args.port_code
            };
        }
    }
}
