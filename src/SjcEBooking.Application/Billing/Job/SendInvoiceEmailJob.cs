// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Linq;
// using System.Net.Mail;
// using System.Text;
// using System.Threading.Tasks;
// using Abp.BackgroundJobs;
// using Abp.Dependency;
// using Abp.Extensions;
// using Abp.Net.Mail;
// using Facade;
// using SjcEBooking.DomainService.Folders;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share;
// using SjcEBooking.DomainService.Share.Po;

// namespace SjcEBooking.Application.Billing.Job
// {
//     public class SendInvoiceEmailJob : AsyncBackgroundJob<SendInvoiceEmailJobArgs>, ITransientDependency
//     {
//         private const string InvoiceTemplateCode = "PDF_INV_000001";
//         private const string InvoiceBusinessTable = "TTL_TEMP";
//         private readonly IRepositoryService _repositoryService;
//         private readonly IFacadeConfiguration _facadeConfiguration;
//         private readonly IEmailSender _emailSender;
//         private readonly IAppFolders _appFolders;

//         public SendInvoiceEmailJob(
//             IRepositoryService repositoryService,
//             IFacadeConfiguration facadeConfiguration,
//             IEmailSender emailSender,
//             IAppFolders appFolders)
//         {
//             _repositoryService = repositoryService;
//             _facadeConfiguration = facadeConfiguration;
//             _emailSender = emailSender;
//             _appFolders = appFolders;
//         }

//         public override async Task ExecuteAsync(SendInvoiceEmailJobArgs args)
//         {
//             if (args == null)
//             {
//                 throw new AppException("invoice email args are required.");
//             }

//             var invoiceNo = args?.invoice_no?.Trim();
//             var ledgerType = args?.ledger_type?.Trim()?.ToUpperInvariant();
//             if (invoiceNo.IsNullOrWhiteSpace())
//             {
//                 throw new AppException("invoice_no is required.");
//             }
//             if (ledgerType != "AR" && ledgerType != "AP")
//             {
//                 throw new AppException("ledger_type must be AR or AP.");
//             }
//             if (args.branch_pk.IsNullOrWhiteSpace())
//             {
//                 throw new AppException("branch_pk is required.");
//             }


//             var invoiceLines = FindInvoiceLines(invoiceNo, ledgerType, args.branch_pk);
//             if (invoiceLines.Count == 0)
//             {
//                 throw new AppException($"Invoice not found: {invoiceNo}");
//             }

//             var linePks = invoiceLines.Select(x => x.pk).ToList();
//             var renderTask = _repositoryService.PdfRenderTaskRepository.GetAllReadonly()
//                 .Where(x => linePks.Contains(x.business_pk)
//                     && x.business_table == InvoiceBusinessTable
//                     && x.template_code == InvoiceTemplateCode
//                     && x.status == "SUCCESS"
//                     && !string.IsNullOrEmpty(x.output_relative_path))
//                 .OrderByDescending(x => x.CreationTime)
//                 .ThenByDescending(x => x.Id)
//                 .FirstOrDefault();
//             if (renderTask == null)
//             {
//                 throw new AppException($"Invoice PDF render task not found for invoice {invoiceNo}.");
//             }

//             var attachmentPath = SendInvoiceEmailJobFormatter.BuildAttachmentPath(_appFolders.WebRootPath, renderTask.output_relative_path);
//             if (attachmentPath.IsNullOrWhiteSpace() || !File.Exists(attachmentPath))
//             {
//                 throw new AppException($"Invoice PDF attachment not found: {attachmentPath}");
//             }

//             var emailData = BuildEmailData(invoiceNo, ledgerType, invoiceLines);
//             using (var message = new MailMessage())
//             {
//                 if (_facadeConfiguration.IsDevelopment)
//                 {
//                     message.To.Add("bb3803209@126.com");
//                     message.CC.Add("helpdesk@sjclemenger.com");
//                 }
//                 else
//                 {
//                     if (!args.user_id.HasValue)
//                     {
//                         throw new AppException("User is required.");
//                     }
//                     var user = _repositoryService.SysUserRepository.GetAllReadonly()
//                         .FirstOrDefault(a => a.Id == args.user_id.Value);
//                     if (user == null)
//                     {
//                         throw new AppException($"User is not found: {args.user_id.Value}");
//                     }
//                     if (user.email_address.IsNullOrWhiteSpace())
//                     {
//                         throw new AppException($"User Email is not found, User Name: {user.full_name}, User Id: {args.user_id.Value}");
//                     }
//                     message.To.Add(user.email_address);
//                     message.CC.Add("helpdesk@sjclemenger.com");
//                 }

//                 message.Subject = SendInvoiceEmailJobFormatter.BuildSubject(emailData.InvoiceNo, emailData.LedgerType, emailData.ShipmentNo);
//                 message.Body = SendInvoiceEmailJobFormatter.BuildBody(emailData);
//                 message.BodyEncoding = Encoding.UTF8;
//                 message.SubjectEncoding = Encoding.UTF8;
//                 message.IsBodyHtml = true;
//                 message.Attachments.Add(new Attachment(attachmentPath));

//                 await _emailSender.SendAsync(message);
//             }
//         }

//         private List<TTL_TEMP_LINES> FindInvoiceLines(string invoiceNo, string ledgerType, string branchPk)
//         {
//             var query = _repositoryService.TtlTempLinesRepository.GetAllReadonly()
//                 .Where(x => x.ttl_is_cancelled == 0
//                     && x.ttl_branch == branchPk
//                     && x.ttl_line_type == ledgerType);

//             query = ledgerType == "AP"
//                 ? query.Where(x => x.ttl_consolidated_invoice_ref == invoiceNo)
//                 : query.Where(x => x.ttl_temp_number == invoiceNo);

//             return query.OrderBy(x => x.ttl_sequence).ThenBy(x => x.Id).ToList();
//         }

//         private SendInvoiceEmailJobEmailData BuildEmailData(string invoiceNo, string ledgerType, List<TTL_TEMP_LINES> invoiceLines)
//         {
//             var firstLine = invoiceLines.First();
//             var job = firstLine.ttl_job.IsNullOrWhiteSpace()
//                 ? null
//                 : _repositoryService.JobJobRepository.GetAllReadonly().FirstOrDefault(x => x.pk == firstLine.ttl_job);

//             SHP_SHIPMENT shipment = null;
//             if (job?.job_parent_table_code == "SHP" && !job.job_parent_id.IsNullOrWhiteSpace())
//             {
//                 shipment = _repositoryService.ShpShipmentRepository.GetAllReadonly().FirstOrDefault(x => x.pk == job.job_parent_id);
//             }

//             var header = firstLine.ttl_tth.IsNullOrWhiteSpace()
//                 ? null
//                 : _repositoryService.TthTransactionHeaderRepository.GetAllReadonly().FirstOrDefault(x => x.pk == firstLine.ttl_tth);

//             var billingParty = ResolveBillingParty(firstLine.ttl_billing_party);
//             var invoiceDate = FirstNonEmpty(header?.tth_invoice_date, ledgerType == "AP" ? firstLine.ttl_tax_date : firstLine.ttl_post_date);
//             var amount = invoiceLines.Any(x => x.ttl_home_invoice_amount.HasValue)
//                 ? invoiceLines.Sum(x => x.ttl_home_invoice_amount ?? 0m)
//                 : invoiceLines.Sum(x => x.ttl_ts_amount ?? 0m);
//             var currency = FirstNonEmpty(firstLine.ttl_invoice_currency, firstLine.ttl_ts_currency);

//             return new SendInvoiceEmailJobEmailData
//             {
//                 InvoiceNo = invoiceNo,
//                 LedgerType = ledgerType,
//                 BillingParty = billingParty,
//                 JobNo = job?.job_job_num ?? string.Empty,
//                 ShipmentNo = shipment?.shp_consign_no ?? string.Empty,
//                 InvoiceDate = invoiceDate,
//                 DueDate = header?.tth_due_date ?? string.Empty,
//                 Currency = currency,
//                 Amount = amount.ToString("0.00"),
//                 Origin = FirstNonEmpty(shipment?.shp_origin_name, shipment?.shp_origin),
//                 Destination = FirstNonEmpty(shipment?.shp_destination_name, shipment?.shp_destination),
//                 Etd = shipment?.shp_etd ?? string.Empty,
//                 Eta = shipment?.shp_eta ?? string.Empty
//             };
//         }

//         private string ResolveBillingParty(string billingPartyPk)
//         {
//             if (billingPartyPk.IsNullOrWhiteSpace())
//             {
//                 return string.Empty;
//             }

//             var org = _repositoryService.OrgHeaderRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == billingPartyPk);

//             return FirstNonEmpty(org?.org_full_name, org?.org_code, billingPartyPk);
//         }

//         private static string FirstNonEmpty(params string[] values)
//         {
//             return values.FirstOrDefault(x => !x.IsNullOrWhiteSpace())?.Trim() ?? string.Empty;
//         }
//     }

//     public static class SendInvoiceEmailJobFormatter
//     {
//         public static string BuildSubject(string invoiceNo, string ledgerType, string shipmentNo)
//         {
//             return $"[FirstCargo Freight] Invoice {invoiceNo ?? string.Empty} - {ledgerType ?? string.Empty} / {shipmentNo ?? string.Empty}";
//         }

//         public static string BuildBody(SendInvoiceEmailJobEmailData data)
//         {
//             data ??= new SendInvoiceEmailJobEmailData();

//             var sb = new StringBuilder();
//             sb.Append("<!DOCTYPE html><html><body style=\"font-family:Arial,sans-serif;font-size:14px;color:#222;\">");
//             sb.Append("<p>Dear Team,</p>");
//             sb.Append("<p>Attached with Invoice for review.</p>");
//             sb.Append("<table align=\"center\" border=\"1\" bordercolor=\"#4190de\" cellpadding=\"5\" cellspacing=\"0\" width=\"600\" bgcolor=\"#e9e9e9\" style=\"border-collapse:collapse;margin:20px 0;\">");
//             AppendTitleRow(sb, data.InvoiceNo, data.LedgerType);
//             AppendRow(sb, "Invoice No.", data.InvoiceNo);
//             AppendRow(sb, "Ledger Type", data.LedgerType);
//             AppendRow(sb, "Billing Party", data.BillingParty);
//             AppendRow(sb, "Job No.", data.JobNo);
//             AppendRow(sb, "Shipment No.", data.ShipmentNo);
//             AppendRow(sb, "Invoice Date", data.InvoiceDate);
//             AppendRow(sb, "Due Date", data.DueDate);
//             AppendRow(sb, "Currency", data.Currency);
//             AppendRow(sb, "Amount", data.Amount);
//             AppendRow(sb, "Origin", data.Origin);
//             AppendRow(sb, "Destination", data.Destination);
//             AppendRow(sb, "ETD", data.Etd);
//             AppendRow(sb, "ETA", data.Eta);
//             sb.Append("</table>");
//             sb.Append("<p>Best regards,</p>");
//             sb.Append("<p>FirstCargo Freight System Notification - Freight</p>");
//             sb.Append("</body></html>");
//             return sb.ToString();
//         }

//         public static string BuildAttachmentPath(string webRootPath, string outputRelativePath)
//         {
//             if (webRootPath.IsNullOrWhiteSpace() || outputRelativePath.IsNullOrWhiteSpace())
//             {
//                 return null;
//             }

//             var normalized = outputRelativePath.Trim().TrimStart('/', '\\')
//                 .Replace('/', Path.DirectorySeparatorChar)
//                 .Replace('\\', Path.DirectorySeparatorChar);

//             return Path.Combine(webRootPath, normalized);
//         }

//         private static void AppendTitleRow(StringBuilder sb, string invoiceNo, string ledgerType)
//         {
//             sb.Append("<tr>");
//             sb.Append("<th style=\"background-color: #4190de; height: 50px;color: #fff; font-size: 1.25rem\">");
//             sb.Append("<b>");
//             sb.Append($"Invoice {HtmlEncode(invoiceNo)} - {HtmlEncode(ledgerType)}");
//             sb.Append("</b>");
//             sb.Append("</th>");
//             sb.Append("</tr>");
//         }

//         private static void AppendRow(StringBuilder sb, string label, string value)
//         {
//             sb.Append("<tr>");
//             sb.Append($"<td style=\"font-size: 0.875rem;\"><b>{HtmlEncode(label)}:</b>&nbsp;&nbsp;{HtmlEncode(value)}</td>");
//             sb.Append("</tr>");
//         }

//         private static string HtmlEncode(string value)
//         {
//             if (value == null)
//             {
//                 return string.Empty;
//             }

//             return value
//                 .Replace("&", "&amp;")
//                 .Replace("<", "&lt;")
//                 .Replace(">", "&gt;")
//                 .Replace("\"", "&quot;")
//                 .Replace("'", "&#39;");
//         }
//     }

//     public class SendInvoiceEmailJobEmailData
//     {
//         public string InvoiceNo { get; set; }
//         public string LedgerType { get; set; }
//         public string BillingParty { get; set; }
//         public string JobNo { get; set; }
//         public string ShipmentNo { get; set; }
//         public string InvoiceDate { get; set; }
//         public string DueDate { get; set; }
//         public string Currency { get; set; }
//         public string Amount { get; set; }
//         public string Origin { get; set; }
//         public string Destination { get; set; }
//         public string Etd { get; set; }
//         public string Eta { get; set; }
//     }
// }
