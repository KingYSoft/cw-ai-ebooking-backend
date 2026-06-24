// using Abp.Timing;
// using SjcEBooking.Application.Pdf.Dto;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Text;

// public static class ConsolInvoicePdfTemplateFactory
// {
//     public static ConsolInvoicePdfTemplateDto Build(
//         IRepositoryService repositoryService,
//         CON_CONSOL consol,
//         UserSessionInfoDto session,
//         string contentRootPath)
//     {
//         if (repositoryService == null)
//             throw new ArgumentNullException(nameof(repositoryService));

//         if (consol == null)
//             throw new ArgumentNullException(nameof(consol));

//         if (session == null)
//             throw new ArgumentNullException(nameof(session));

//         var branch = repositoryService.SysBranchRepository.GetAllReadonly()
//             .FirstOrDefault(x => x.pk == session.branch_pk);

//         var company = repositoryService.SysCompanyRepository.GetAllReadonly()
//             .FirstOrDefault(x => x.pk == session.company_pk);

//         var cslLinks = repositoryService.CslConShipRepository.GetAllReadonly()
//             .Where(x => x.csl_consol == consol.pk)
//             .OrderBy(x => x.Id)
//             .ToList();

//         var shipmentPks = cslLinks
//             .Where(x => !string.IsNullOrWhiteSpace(x.csl_shipment))
//             .Select(x => x.csl_shipment)
//             .Distinct()
//             .ToList();

//         var shipmentPkOrder = cslLinks
//             .Where(x => !string.IsNullOrWhiteSpace(x.csl_shipment))
//             .Select((x, index) => new { x.csl_shipment, index })
//             .GroupBy(x => x.csl_shipment)
//             .ToDictionary(g => g.Key, g => g.Min(x => x.index));

//         var shipments = repositoryService.ShpShipmentRepository.GetAllReadonly()
//             .Where(x => shipmentPks.Contains(x.pk))
//             .ToList()
//             .OrderBy(x => shipmentPkOrder.ContainsKey(x.pk) ? shipmentPkOrder[x.pk] : int.MaxValue)
//             .ToList();

//         var docDataMap = repositoryService.JobDocDataRepository.GetAllReadonly()
//             .Where(x => x.parent_table == "SHP" && shipmentPks.Contains(x.related_key))
//             .ToList()
//             .Where(x => !string.IsNullOrWhiteSpace(x.related_key))
//             .GroupBy(x => x.related_key)
//             .ToDictionary(
//                 g => g.Key,
//                 g => g.OrderByDescending(x => x.CreationTime)
//                       .ThenByDescending(x => x.Id)
//                       .First());

//         var jobList = repositoryService.JobJobRepository.GetAllReadonly()
//             .Where(x => x.job_parent_table_code == "SHP"
//                 && x.job_is_active == 1
//                 && shipmentPks.Contains(x.job_parent_id))
//             .ToList();

//         var jobPks = jobList
//             .Where(x => !string.IsNullOrWhiteSpace(x.pk))
//             .Select(x => x.pk)
//             .Distinct()
//             .ToList();

//         //var chargeList = repositoryService.JchJobChargeRepository.GetAllReadonly()
//         //    .Where(x => jobPks.Contains(x.jch_job))
//         //    .ToList()
//         //    .OrderBy(x => x.jch_display_sequence ?? int.MaxValue)
//         //    .ThenBy(x => x.jch_sort_num)
//         //    .ThenBy(x => x.Id)
//         //    .ToList();

//         var importAgentAddress = BuildImportAgentAddress(repositoryService, consol);

//         var containers = repositoryService.CtrContainerRepository.GetAllReadonly()
//             .Where(x => x.ctr_consol == consol.pk && x.ctr_is_active == 1)
//             .ToList();

//         var totals = BuildInvoiceTotals(consol, containers, shipments);

//         var ttlLines = repositoryService.TtlTempLinesRepository.GetAllReadonly()
//     .Where(x => jobPks.Contains(x.ttl_job))
//     .ToList()
//     .OrderBy(x => x.ttl_sequence)
//     .ThenBy(x => x.Id)
//     .ToList();

//         var chargePks = ttlLines
//             .Select(x => x.job_charge_pk)
//             .Where(x => !string.IsNullOrWhiteSpace(x))
//             .Distinct()
//             .ToList();

//         var chargeMap = repositoryService.JchJobChargeRepository.GetAllReadonly()
//             .Where(x => chargePks.Contains(x.pk))
//             .ToList()
//             .GroupBy(x => x.pk)
//             .ToDictionary(g => g.Key, g => g.First());

//         var invoiceJobs = BuildInvoiceJobs(
//             shipments,
//             jobList,
//             ttlLines,
//             chargeMap,
//             docDataMap,
//             consol);

//         var invoiceTotal = invoiceJobs.Sum(x => x.JobTotal);
//         var customerId = GetCustomerId(importAgentAddress, consol);
//         var printedBy = !string.IsNullOrWhiteSpace(session.full_name)
//             ? session.full_name
//             : session.login_name ?? string.Empty;

//         return new ConsolInvoicePdfTemplateDto
//         {
//             LogoBase64 = GetBranchLogoDataUri(repositoryService, session, contentRootPath),

//             CompanyName = company?.name ?? branch?.branch_name ?? string.Empty,
//             CompanyAddress1 = branch?.address1 ?? string.Empty,
//             CompanyAddress2 = branch?.address2 ?? string.Empty,
//             CompanyPhone = !string.IsNullOrWhiteSpace(branch?.phone) ? $"Phone: {branch.phone}" : string.Empty,

//             InvoiceNo = BuildInvoiceNo(consol),
//             PageNumber = 1,
//             TotalPages = 1,

//             BillToLines = BuildBillToLines(importAgentAddress),

//             InvoiceDate = Clock.Now,
//             CustomerId = customerId,
//             ConsolNo = consol.con_unique_consign_ref ?? string.Empty,
//             RegistrationNo = string.Empty,
//             DueDate = Clock.Now,
//             Terms = NormalizeFreightTerms(consol.con_prepaid_collect),

//             PrintedBy = printedBy,

//             ExportAgent = branch?.branch_name ?? branch?.code ?? string.Empty,
//             ImportAgent = importAgentAddress?.add_address_name ?? string.Empty,
//             Carrier = consol.con_carrier ?? string.Empty,

//             Loading = PickFirstNonEmpty(consol.con_load_port, consol.con_origin),
//             Etd = ParseDate(consol.con_etd),
//             Discharge = PickFirstNonEmpty(consol.con_discharge_port, consol.con_destination),
//             Eta = ParseDate(consol.con_eta),

//             CarrierReference = consol.con_booking_reference ?? string.Empty,
//             ClientReference = consol.con_agents_reference ?? string.Empty,
//             Weight = $"{totals.TotalWeight}KG",
//             Volume = $"{totals.TotalVolume}M3",
//             VesselVoyageImo = SafeJoin("/", consol.con_vessel, consol.con_voyage, GetVesselImo(repositoryService, consol.con_vessel)),
//             Containers = BuildContainerText(containers),

//             Jobs = invoiceJobs,

//             SubTotal = invoiceTotal,
//             Gst = 0m,
//             TotalUsd = invoiceTotal,
//             BalanceDue = invoiceTotal,

//             Bank = BuildDefaultBankInfo(),
//             CompanyAddressLines = BuildCompanyAddressLines(branch),
//             PayRef = SafeJoin(" ", customerId, BuildInvoiceNo(consol)),
//             IssuedBy = printedBy
//         };
//     }

//     private static List<InvoiceJobChargeDto> BuildInvoiceJobs(
//         List<SHP_SHIPMENT> shipments,
//         List<JOB_JOB> jobList,
//         List<TTL_TEMP_LINES> ttlLines,
//         Dictionary<string, JCH_JOB_CHARGE> chargeMap,
//         Dictionary<string, JOB_DOC_DATA> docDataMap,
//         CON_CONSOL consol)
//     {
//         var rows = new List<InvoiceJobChargeDto>();

//         shipments ??= new List<SHP_SHIPMENT>();
//         jobList ??= new List<JOB_JOB>();
//         ttlLines ??= new List<TTL_TEMP_LINES>();
//         chargeMap ??= new Dictionary<string, JCH_JOB_CHARGE>();
//         docDataMap ??= new Dictionary<string, JOB_DOC_DATA>();

//         var jobsByShipment = jobList
//             .Where(x => !string.IsNullOrWhiteSpace(x.job_parent_id))
//             .GroupBy(x => x.job_parent_id)
//             .ToDictionary(
//                 g => g.Key,
//                 g => g.OrderByDescending(x => x.CreationTime)
//                       .ThenByDescending(x => x.Id)
//                       .First());

//         var ttlLinesByJob = ttlLines
//             .Where(x => !string.IsNullOrWhiteSpace(x.ttl_job))
//             .GroupBy(x => x.ttl_job)
//             .ToDictionary(
//                 g => g.Key,
//                 g => g.OrderBy(x => x.ttl_sequence)
//                       .ThenBy(x => x.Id)
//                       .ToList());

//         foreach (var shipment in shipments)
//         {
//             docDataMap.TryGetValue(shipment.pk, out var doc);
//             jobsByShipment.TryGetValue(shipment.pk, out var job);

//             if (job == null || string.IsNullOrWhiteSpace(job.pk))
//                 continue;

//             ttlLinesByJob.TryGetValue(job.pk, out var jobTtlLines);
//             jobTtlLines ??= new List<TTL_TEMP_LINES>();

//             var chargeLines = jobTtlLines
//                 .Where(IsPrintableInvoiceLine)
//                 .Select(x => BuildChargeLineFromTtl(x, chargeMap))
//                 .Where(x => x.Amount != 0m || !string.IsNullOrWhiteSpace(x.Description))
//                 .ToList();

//             if (!chargeLines.Any())
//                 continue;

//             rows.Add(new InvoiceJobChargeDto
//             {
//                 JobNo = job.job_job_num ?? string.Empty,
//                 Ref = BuildShipmentRef(shipment, doc),
//                 HblNo = PickFirstNonEmpty(doc?.housebill_number, shipment.shp_house_bill),
//                 ConsignorConsignee = BuildConsignorConsignee(doc),

//                 ShipperCode = doc?.shipper_code ?? string.Empty,
//                 ShipperName = PickFirstNonEmpty(doc?.shipper_name, doc?.shipper_name_desc),
//                 ConsigneeCode = doc?.consignee_code ?? string.Empty,
//                 ConsigneeName = PickFirstNonEmpty(doc?.consignee_name, doc?.consignee_name_desc),

//                 Weight = shipment.shp_actual_weight ?? 0m,
//                 Volume = shipment.shp_actual_volume ?? 0m,
//                 WeightText = FormatNumberWithUnit(shipment.shp_actual_weight, shipment.shp_unit_of_weight),
//                 VolumeText = FormatNumberWithUnit(shipment.shp_actual_volume, shipment.shp_unit_of_volume),

//                 Charges = chargeLines
//             });
//         }

//         return rows;
//     }
//     private static ADD_JOB_ADDRESS BuildImportAgentAddress(
//         IRepositoryService repositoryService,
//         CON_CONSOL consol)
//     {
//         if (consol == null)
//             return null;

//         var addJobAddress = repositoryService.AddJobAddressRepository.GetAllReadonly()
//             .FirstOrDefault(x =>
//                 x.add_parent_id == consol.pk &&
//                 x.add_parent_table_code == "CON" &&
//                 x.add_is_active == 1 &&
//                 x.add_address_type == "OVERSEAS_AGENT");

//         if (addJobAddress != null)
//             return addJobAddress;

//         return repositoryService.AddJobAddressRepository.GetAllReadonly()
//             .FirstOrDefault(x =>
//                 x.add_parent_id == consol.pk &&
//                 x.add_parent_table_code == "CON" &&
//                 x.add_is_active == 1);
//     }

//     private static List<string> BuildBillToLines(ADD_JOB_ADDRESS address)
//     {
//         if (address == null)
//             return new List<string>();

//         var lines = new List<string>();

//         AddIfNotEmpty(lines, address.add_address_name);
//         AddIfNotEmpty(lines, address.add_address1);
//         AddIfNotEmpty(lines, address.add_address2);
//         AddIfNotEmpty(lines, address.add_address3);

//         var cityLine = SafeJoin(" ", address.add_city, address.add_state, address.add_postal_code);
//         AddIfNotEmpty(lines, cityLine);
//         AddIfNotEmpty(lines, address.add_country_code);

//         return lines;
//     }

//     private static string GetCustomerId(ADD_JOB_ADDRESS address, CON_CONSOL consol)
//     {
//         return PickFirstNonEmpty(
//             address?.add_address_code,
//             address?.add_address_short_code,
//             address?.add_address,
//             consol?.con_receiving_forwarder_address,
//             consol?.con_sending_forwarder_address,
//             string.Empty);
//     }
//     private static string BuildInvoiceNo(CON_CONSOL consol)
//     {
//         return PickFirstNonEmpty(
//             consol?.con_unique_consign_ref,
//             consol?.con_master_bill_num,
//             consol?.con_booking_reference,
//             consol?.con_agents_reference,
//             string.Empty);
//     }

//     private static string BuildShipmentRef(SHP_SHIPMENT shipment, JOB_DOC_DATA doc)
//     {
//         var hbl = PickFirstNonEmpty(doc?.housebill_number, shipment?.shp_house_bill, shipment?.shp_consign_no);
//         var origin = PickFirstNonEmpty(doc?.origin_code, shipment?.shp_origin);
//         var destination = PickFirstNonEmpty(doc?.destination_code, shipment?.shp_destination);

//         var route = string.Empty;
//         if (!string.IsNullOrWhiteSpace(origin) || !string.IsNullOrWhiteSpace(destination))
//             route = $"({origin}/{destination})";

//         return SafeJoin("", hbl, route);
//     }

//     private static string BuildConsignorConsignee(JOB_DOC_DATA doc)
//     {
//         if (doc == null)
//             return string.Empty;

//         var shipper = PickFirstNonEmpty(doc.shipper_name, doc.shipper_name_desc, doc.shipper_address_desc);
//         var consignee = PickFirstNonEmpty(doc.consignee_name, doc.consignee_name_desc, doc.consignee_address_desc);

//         return SafeJoin(" / ", shipper, consignee);
//     }

//     private static (string TotalWeight, string TotalVolume) BuildInvoiceTotals(
//         CON_CONSOL consol,
//         List<CTR_CONTAINER> containers,
//         List<SHP_SHIPMENT> shipments)
//     {
//         containers ??= new List<CTR_CONTAINER>();
//         shipments ??= new List<SHP_SHIPMENT>();

//         var weight = 0m;
//         var volume = 0m;

//         if (containers.Any())
//         {
//             weight = containers.Sum(x => x.ctr_gross_weight ?? 0m);
//             volume = containers.Sum(x => x.ctr_volume ?? 0m);
//         }
//         else
//         {
//             weight = shipments.Sum(x => x.shp_actual_weight ?? 0m);
//             volume = shipments.Sum(x => x.shp_actual_volume ?? 0m);
//         }

//         if (consol?.con_total_gw.HasValue == true && consol.con_total_gw.Value > 0)
//             weight = consol.con_total_gw.Value;

//         if (consol?.con_total_cbm.HasValue == true && consol.con_total_cbm.Value > 0)
//             volume = consol.con_total_cbm.Value;

//         return (
//             weight.ToString("0.###", CultureInfo.InvariantCulture),
//             volume.ToString("0.###", CultureInfo.InvariantCulture)
//         );
//     }

//     private static string BuildContainerText(List<CTR_CONTAINER> containers)
//     {
//         if (containers == null || !containers.Any())
//             return string.Empty;

//         return string.Join(", ", containers
//             .Where(x => !string.IsNullOrWhiteSpace(x.ctr_container_num))
//             .OrderBy(x => x.Id)
//             .Select(x =>
//             {
//                 var packs = x.ctr_pack_count.HasValue && x.ctr_pack_count.Value > 0
//                     ? $" - {x.ctr_pack_count.Value}{x.ctr_pack_type}"
//                     : string.Empty;

//                 return $"{x.ctr_container_num}{packs}";
//             }));
//     }

//     private static BankInfoDto BuildDefaultBankInfo()
//     {
//         return new BankInfoDto
//         {
//             BankName = "BANK OF CHINA (HONG KONG) LIMITED",
//             Swift = "BKCHHKHHXXX",
//             Account = "012-891-9-224463-4 USD",
//             BankAddressLines = new List<string>
//             {
//                 "1 GARDEN ROAD, HONG KONG"
//             }
//         };
//     }

//     private static List<string> BuildCompanyAddressLines(SYS_BRANCH branch)
//     {
//         var lines = new List<string>();
//         if (branch == null)
//             return lines;

//         AddIfNotEmpty(lines, branch.branch_name);
//         AddIfNotEmpty(lines, branch.address1);
//         AddIfNotEmpty(lines, branch.address2);
//         AddIfNotEmpty(lines, branch.address3);

//         var cityLine = SafeJoin(" ", branch.city, branch.state, branch.postal_code);
//         AddIfNotEmpty(lines, cityLine);
//         AddIfNotEmpty(lines, branch.country_code);

//         return lines;
//     }

//     private static string GetVesselImo(IRepositoryService repositoryService, string vesselName)
//     {
//         if (string.IsNullOrWhiteSpace(vesselName))
//             return string.Empty;

//         var vessel = repositoryService.VesselListRepository.GetAllReadonly()
//             .FirstOrDefault(x => x.vessel_name == vesselName && x.is_active == 1);

//         // 如果实体里有 IMO 字段，请改成 vessel.vessel_imo / vessel.imo_number 等真实字段。
//         return vessel?.vessel_name ?? string.Empty;
//     }

//     private static string GetBranchLogoDataUri(
//         IRepositoryService repositoryService,
//         UserSessionInfoDto session,
//         string contentRootPath)
//     {
//         var logoFileName = string.Empty;

//         if (session != null && !string.IsNullOrWhiteSpace(session.branch_code))
//         {
//             var branchInfo = repositoryService.SysBranchRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.code == session.branch_code);

//             if (branchInfo != null && !string.IsNullOrWhiteSpace(branchInfo.invoice_logo))
//                 logoFileName = Path.GetFileName(branchInfo.invoice_logo);
//         }

//         if (string.IsNullOrWhiteSpace(logoFileName))
//             logoFileName = "PDF_CON_000001.png";

//         var logoFullPath = Path.Combine(contentRootPath, "PdfTemplates", "LogoImage", logoFileName);

//         if (!File.Exists(logoFullPath))
//             logoFullPath = Path.Combine(contentRootPath, "PdfTemplates", "LogoImage", "logo.png");

//         if (!File.Exists(logoFullPath))
//             return string.Empty;

//         var fileBytes = File.ReadAllBytes(logoFullPath);
//         var base64 = Convert.ToBase64String(fileBytes);
//         var contentType = GetImageContentType(logoFullPath);

//         return $"data:{contentType};base64,{base64}";
//     }

//     private static string GetImageContentType(string filePath)
//     {
//         var ext = Path.GetExtension(filePath)?.ToLowerInvariant();
//         return ext switch
//         {
//             ".jpg" or ".jpeg" => "image/jpeg",
//             ".png" => "image/png",
//             ".gif" => "image/gif",
//             ".webp" => "image/webp",
//             ".svg" => "image/svg+xml",
//             _ => "application/octet-stream"
//         };
//     }

//     private static DateTime? ParseDate(string text)
//     {
//         if (string.IsNullOrWhiteSpace(text))
//             return null;

//         if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)
//             || DateTime.TryParse(text, out dt))
//         {
//             return dt;
//         }

//         return null;
//     }

//     private static string NormalizeFreightTerms(string text)
//     {
//         if (string.IsNullOrWhiteSpace(text))
//             return string.Empty;

//         var value = text.Trim().ToUpperInvariant();

//         return value switch
//         {
//             "P" or "PP" or "PREPAID" => "Prepaid",
//             "C" or "CC" or "COLLECT" => "Collect",
//             "COD" => "Cash on Delivery",
//             _ => text
//         };
//     }

//     private static string FormatNumberWithUnit(decimal? number, string unit)
//     {
//         if (!number.HasValue)
//             return string.Empty;

//         var numText = number.Value.ToString("0.###", CultureInfo.InvariantCulture);
//         return string.IsNullOrWhiteSpace(unit) ? numText : $"{numText}{unit}";
//     }

//     private static string SafeJoin(string separator, params string[] values)
//     {
//         return string.Join(separator, values
//             .Where(x => !string.IsNullOrWhiteSpace(x))
//             .Select(x => x.Trim()));
//     }

//     private static string PickFirstNonEmpty(params string[] values)
//     {
//         return values?.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim() ?? string.Empty;
//     }

//     private static void AddIfNotEmpty(List<string> lines, string value)
//     {
//         if (!string.IsNullOrWhiteSpace(value))
//             lines.Add(value.Trim());
//     }

//     private static string NormalizeText(string text)
//     {
//         if (string.IsNullOrWhiteSpace(text))
//             return string.Empty;

//         return text
//             .Replace("\r\n", " ")
//             .Replace("\n", " ")
//             .Replace("\r", " ")
//             .Trim();
//     }

//     private static bool IsPrintableInvoiceLine(TTL_TEMP_LINES line)
//     {
//         if (line == null)
//             return false;

//         var amount = line.ttl_home_invoice_amount
//             ?? line.ttl_ts_amount
//             ?? line.ttl_home_amount
//             ?? 0m;

//         return amount != 0m || !string.IsNullOrWhiteSpace(line.ttl_desc);
//     }

//     private static InvoiceChargeLinesDto BuildChargeLineFromTtl(
//         TTL_TEMP_LINES line,
//         Dictionary<string, JCH_JOB_CHARGE> chargeMap)
//     {
//         JCH_JOB_CHARGE jch = null;

//         if (!string.IsNullOrWhiteSpace(line.job_charge_pk))
//             chargeMap?.TryGetValue(line.job_charge_pk, out jch);

//         var qty = line.ttl_unit_qty ?? 1m;
//         var rate = line.ttl_unit_price ?? 0m;
//         var amount = line.ttl_home_invoice_amount
//             ?? line.ttl_ts_amount
//             ?? line.ttl_home_amount
//             ?? 0m;

//         var currency = PickFirstNonEmpty(
//             line.ttl_invoice_currency,
//             line.ttl_ts_currency,
//             jch?.jch_sell_invoice_currency,
//             jch?.jch_sell_currency,
//             "USD");

//         return new InvoiceChargeLinesDto
//         {
//             ChargeCode = line.ttl_charge_code ?? jch?.jch_charge_code ?? string.Empty,
//             Description = PickFirstNonEmpty(line.ttl_desc, jch?.jch_charge_desc?.ToString(), jch?.jch_charge_code),
//             Qty = qty,
//             Unit = line.ttl_unit ?? jch?.jch_unit ?? string.Empty,
//             Rate = rate,
//             Currency = currency,
//             Amount = Math.Round(amount, 2)
//         };
//     }
// }
