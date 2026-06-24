
// using System;
// using System.IO;
// using System.Linq;
// using System.Net.Mail;
// using System.Text;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using Abp.BackgroundJobs;
// using Abp.Dependency;
// using Abp.Extensions;
// using Abp.Net.Mail;
// using SjcEBooking.DomainService.Folders;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using Facade;

// namespace SjcEBooking.Application.Shipment.Job
// {
//     public class SendHouseBillEmailJob : AsyncBackgroundJob<SendHouseBillEmailJobArgs>, ITransientDependency
//     {
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly IRepositoryService _repositoryService;
//         private readonly IFacadeConfiguration _facadeConfiguration;
//         private readonly IEmailSender _emailSender;
//         private readonly IAppFolders _appFolders;

//         public SendHouseBillEmailJob(IAppSqlServerRepository appSqlServerRepository,
//             IRepositoryService repositoryService,
//             IFacadeConfiguration facadeConfiguration,
//             IEmailSender emailSender,
//             IAppFolders appFolders)
//         {
//             _appSqlServerRepository = appSqlServerRepository;
//             _repositoryService = repositoryService;
//             _facadeConfiguration = facadeConfiguration;
//             _emailSender = emailSender;
//             _appFolders = appFolders;
//         }

//         public override async Task ExecuteAsync(SendHouseBillEmailJobArgs args)
//         {
//             if (args == null || args.shipment_pk.IsNullOrWhiteSpace())
//             {
//                 throw new AppException("shipment_pk is required.");
//             }

//             var shipment = _repositoryService.ShpShipmentRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == args.shipment_pk);
//             if (shipment == null)
//             {
//                 throw new AppException($"Shipment not found: {args.shipment_pk}");
//             }

//             var renderTask = _repositoryService.PdfRenderTaskRepository.GetAllReadonly()
//                 .Where(x => x.business_pk == args.shipment_pk
//                     && x.business_table == "SHP"
//                     && x.template_code == args.template_code
//                     && x.status == "SUCCESS"
//                     && !string.IsNullOrEmpty(x.output_relative_path))
//                 .OrderByDescending(x => x.CreationTime)
//                 .ThenByDescending(x => x.Id)
//                 .FirstOrDefault();
//             if (renderTask == null)
//             {
//                 throw new AppException($"House Bill PDF render task not found for shipment {args.shipment_pk} and template {args.template_code}.");
//             }

//             var attachmentPath = SendHouseBillEmailJobFormatter.BuildAttachmentPath(_appFolders.WebRootPath, renderTask.output_relative_path);
//             if (attachmentPath.IsNullOrWhiteSpace() || !File.Exists(attachmentPath))
//             {
//                 throw new AppException($"House Bill PDF attachment not found: {attachmentPath}");
//             }

//             var emailData = BuildEmailData(args.shipment_pk, shipment);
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
//                     if (string.IsNullOrWhiteSpace(user.email_address))
//                     {
//                         throw new AppException($"User Email is not found, User Name: {user.full_name}, User Id: {args.user_id.Value}");
//                     }
//                     message.To.Add(user.email_address);
//                     message.CC.Add("helpdesk@sjclemenger.com");
//                 }
//                 message.Subject = SendHouseBillEmailJobFormatter.BuildSubject(emailData.HouseBillNo, emailData.BranchCode, emailData.ShipmentNo);
//                 message.Body = SendHouseBillEmailJobFormatter.BuildBody(emailData);
//                 message.BodyEncoding = Encoding.UTF8;
//                 message.SubjectEncoding = Encoding.UTF8;
//                 message.IsBodyHtml = true;
//                 message.Attachments.Add(new Attachment(attachmentPath));

//                 await _emailSender.SendAsync(message);
//             }
//         }

//         private SendHouseBillEmailJobEmailData BuildEmailData(string shipmentPk, SHP_SHIPMENT shipment)
//         {
//             var docData = _repositoryService.JobDocDataRepository.GetAllReadonly()
//                 .Where(x => x.parent_table == "SHP" && x.related_key == shipmentPk)
//                 .OrderByDescending(x => x.CreationTime)
//                 .ThenByDescending(x => x.Id)
//                 .FirstOrDefault();

//             var addresses = _repositoryService.AddJobAddressRepository.GetAllReadonly()
//                 .Where(x => x.add_is_active == 1
//                     && x.add_parent_table_code == "SHP"
//                     && x.add_parent_id == shipmentPk)
//                 .ToList();

//             var shipperAddress = addresses.FirstOrDefault(x => x.add_address_type == "SHIPPER");
//             var consigneeAddress = addresses.FirstOrDefault(x => x.add_address_type == "CONSIGNEE");

//             var packingContainerNumbers = _repositoryService.PacJobPackingRepository.GetAllReadonly()
//                 .Where(x => x.pac_is_active == 1 && x.pac_shp == shipmentPk && !string.IsNullOrEmpty(x.pac_container_num))
//                 .Select(x => x.pac_container_num.Trim())
//                 .ToList();

//             var branchCode = ResolveBranchCode(shipmentPk);

//             return new SendHouseBillEmailJobEmailData
//             {
//                 BranchCode = branchCode,
//                 ShipmentNo = shipment.shp_consign_no ?? string.Empty,
//                 HouseBillNo = FirstNonEmpty(shipment.shp_house_bill, docData?.housebill_number),
//                 Shipper = FirstNonEmpty(docData?.shipper_name, shipperAddress?.add_address_name),
//                 Consignee = FirstNonEmpty(docData?.consignee_name, consigneeAddress?.add_address_name),
//                 Origin = FirstNonEmpty(shipment.shp_origin_name, shipment.shp_origin, docData?.origin_name, docData?.origin_code),
//                 Destination = FirstNonEmpty(shipment.shp_destination_name, shipment.shp_destination, docData?.destination_name, docData?.destination_code),
//                 Etd = FirstNonEmpty(shipment.shp_etd, docData?.etd),
//                 Eta = FirstNonEmpty(shipment.shp_eta, docData?.eta),
//                 ContainerNo = SendHouseBillEmailJobFormatter.BuildContainerNo(packingContainerNumbers),
//                 Vessel = docData?.vessel_name ?? string.Empty,
//                 Voyage = docData?.voyage_number ?? string.Empty,
//                 ShipmentId = shipment.Id,
//                 ShipmentPk = shipment.pk,
//                 TransportModel = shipment.shp_transport_mode
//             };
//         }

//         private string ResolveBranchCode(string shipmentPk)
//         {
//             var job = _repositoryService.JobJobRepository.GetAllReadonly()
//                 .Where(x => x.job_is_active == 1
//                     && x.job_parent_table_code == "SHP"
//                     && x.job_parent_id == shipmentPk)
//                 .OrderByDescending(x => x.CreationTime)
//                 .ThenByDescending(x => x.Id)
//                 .FirstOrDefault();
//             if (job == null || job.job_branch.IsNullOrWhiteSpace())
//             {
//                 return string.Empty;
//             }

//             return _repositoryService.SysBranchRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == job.job_branch)?.code ?? string.Empty;
//         }

//         private static string FirstNonEmpty(params string[] values)
//         {
//             return values.FirstOrDefault(x => !x.IsNullOrWhiteSpace())?.Trim() ?? string.Empty;
//         }
//     }

//     public static class SendHouseBillEmailJobFormatter
//     {
//         public static string BuildSubject(string houseBill, string branchCode, string shipmentNo)
//         {
//             return $"[FirstCargo Freight] {houseBill ?? string.Empty} / {branchCode ?? string.Empty} / {shipmentNo ?? string.Empty}";
//         }

//         public static string BuildBody(SendHouseBillEmailJobEmailData data)
//         {
//             data ??= new SendHouseBillEmailJobEmailData();

//             var sb = new StringBuilder();
//             sb.Append("<!DOCTYPE html><html><body style=\"font-family:Arial,sans-serif;font-size:14px;color:#222;\">");
//             sb.Append("<p>Dear Team,</p>");
//             sb.Append("<p>Attached with House Bill for review.</p>");
//             AppendLogo(sb);
//             sb.Append("<table align=\"center\" border=\"1\" bordercolor=\"#4190de\" cellpadding=\"5\" cellspacing=\"0\" width=\"600\" bgcolor=\"#e9e9e9\" style=\"border-collapse:collapse;margin:20px 0;\">");
//             AppendTitleRow(sb, data.Consignee, data.TransportModel);
//             AppendRow(sb, "Shipment No.", data.ShipmentNo);
//             AppendRow(sb, "House Bill No.", data.HouseBillNo);
//             AppendRow(sb, "Shipper", data.Shipper);
//             AppendRow(sb, "Consignee", data.Consignee);
//             AppendRow(sb, "Origin", data.Origin);
//             AppendRow(sb, "Destination", data.Destination);
//             AppendRow(sb, "ETD", data.Etd);
//             AppendRow(sb, "ETA", data.Eta);
//             AppendRow(sb, "Container No.", data.ContainerNo);
//             AppendRow(sb, "Vessel", data.Vessel);
//             AppendRow(sb, "Voyage", data.Voyage);
//             sb.Append("</table>");
//             sb.Append("<p>Best regards,</p>");
//             sb.Append("<p>FirstCargo Freight System Notification - Freight</p>");
//             sb.Append("</body></html>");
//             return sb.ToString();
//         }

//         public static string BuildContainerNo(IEnumerable<string> containerNumbers)
//         {
//             if (containerNumbers == null)
//             {
//                 return string.Empty;
//             }

//             return string.Join(" ", containerNumbers
//                 .Where(x => !x.IsNullOrWhiteSpace())
//                 .Select(x => x.Trim())
//                 .Distinct());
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

//         private static void AppendRow(StringBuilder sb, string label, string value)
//         {
//             sb.Append("<tr>");
//             sb.Append($"<td style=\"font-size: 0.875rem;\"><b>{HtmlEncode(label)}:</b>&nbsp;&nbsp;{HtmlEncode(value)}</td>");
//             sb.Append("</tr>");
//         }
//         private static void AppendTitleRow(StringBuilder sb, string consignee_name, string transport_model)
//         {
//             sb.Append("<tr>");
//             sb.Append("<th style=\"background-color: #4190de; height: 50px;color: #fff; font-size: 1.25rem\">");
//             sb.Append("<b>");
//             sb.Append($"{HtmlEncode(consignee_name)} Shipment - {HtmlEncode(transport_model)}");
//             sb.Append("</b>");
//             sb.Append("</th>");
//             sb.Append("</tr>");
//         }

//         private static void AppendLogo(StringBuilder sb)
//         {
//             sb.Append("<div style=\"display: flex; flex-direction: row; align-items: center; width: 600px; gap: 4px;\">");
//             sb.Append($"<img style=\"width: 25%;\" src=\"data:image/png;base64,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\" />");
//             sb.Append("</div>");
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

//     public class SendHouseBillEmailJobEmailData
//     {
//         public string BranchCode { get; set; }
//         public string ShipmentNo { get; set; }
//         public string HouseBillNo { get; set; }
//         public string Shipper { get; set; }
//         public string Consignee { get; set; }
//         public string Origin { get; set; }
//         public string Destination { get; set; }
//         public string Etd { get; set; }
//         public string Eta { get; set; }
//         public string ContainerNo { get; set; }
//         public string Vessel { get; set; }
//         public string Voyage { get; set; }

//         public string ShipmentPk { get; set; }
//         public string TransportModel { get; set; }
//         public long ShipmentId { get; set; }
//     }
// }
