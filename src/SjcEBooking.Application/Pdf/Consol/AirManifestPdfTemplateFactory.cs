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

// namespace SjcEBooking.Application.Pdf.Consol
// {
//     public static class AirManifestPdfTemplateFactory
//     {
//         private const string WoodPackingDeclarationText =
//             "THIS SHIPMENT DOES NOT CONTAIN SOLID WOOD PACKING MATERIAL";

//         public static AirManifestPdfTemplateDto Build(
//             IRepositoryService repositoryService,
//             CON_CONSOL consol,
//             UserSessionInfoDto session, string contentRootPath)
//         {

//             if (repositoryService == null)
//                 throw new ArgumentNullException(nameof(repositoryService));

//             if (consol == null)
//                 throw new ArgumentNullException(nameof(consol));

//             //测试
//             //session.user_id = 1;
//             //session.branch_pk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";
//             //session.company_pk = "03325E9C-785C-49EE-9459-4F6A10C5FED6";

//             var branch = repositoryService.SysBranchRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == session.branch_pk);
//             var company = repositoryService.SysCompanyRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == session.company_pk);

//             RL_PORT_CODE destPort = null;
//             if (!string.IsNullOrWhiteSpace(consol.con_destination))
//             {
//                 destPort = repositoryService.RlPortCodeRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.rl_code == consol.con_destination);
//             }
//             var mawbNo = GetMasterAirWaybillNo(repositoryService, consol);

//             //var mawbNo = consol.con_master_bill_num;
//             //if (string.IsNullOrWhiteSpace(mawbNo))
//             //{
//             //    var jobMawb = repositoryService.JobMawbRepository.GetAllReadonly()
//             //        .FirstOrDefault(x => x.mwb_con_pk == consol.pk && x.is_active == 1);
//             //    if (jobMawb != null)
//             //        mawbNo = $"{jobMawb.mwb_prefix} -{jobMawb.mwb_number}";
//             //}

//             string consignedToName = string.Empty;
//             string consignedToAddress = string.Empty;
//             string consignedToTel = string.Empty;
//             string consignedToFax = string.Empty;
//             string consignedToVat = string.Empty;

//             // 这里代表 Receiving Forwarder / Destination Agent
//             // 如果你的 CONIGNED TO 是真正的收货人，就不能用这个字段
//             if (!string.IsNullOrWhiteSpace(consol.con_receiving_forwarder_address))
//             {
//                 var orgAddr = repositoryService.OrgAddressRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.pk == consol.con_receiving_forwarder_address);

//                 if (orgAddr != null)
//                 {
//                     consignedToName = orgAddr.company_name;
//                     consignedToAddress = BuildMultiLineAddress(
//                         orgAddr.address1,
//                         orgAddr.address2,
//                         orgAddr.address3,
//                         orgAddr.city,
//                         orgAddr.state,
//                         orgAddr.postal_code,
//                         orgAddr.country_code);
//                     consignedToTel = orgAddr.phone;
//                     consignedToFax = orgAddr.fax;
//                 }
//             }

//             var shipmentResult = GetShipmentsByConsol(repositoryService, consol.pk);
//             var shipmentPks = shipmentResult.ShipmentPks;
//             var shipments = shipmentResult.Shipments;

//             var docDataMap = GetLatestJobDocDataMap(repositoryService, shipmentPks);

//             var hawbRows = BuildHawbRows(shipments, docDataMap);

//             var totalPkgs = shipments.Sum(x =>
//                 x.shp_outer_packs ?? x.shp_total_package_count ?? 0);

//             var totalWt = shipments.Sum(x =>
//                 x.shp_actual_weight ?? 0m);

//             var flightDate = FormatFlightDate(
//                 !string.IsNullOrWhiteSpace(consol.con_etd)
//                     ? consol.con_etd
//                     : consol.con_shipped_on_board_date);

//             return new AirManifestPdfTemplateDto
//             {
//                 LogoDataUri = GetBranchLogoDataUri(repositoryService, session, contentRootPath),

//                 CompanyName = company?.name ?? string.Empty,
//                 CompanyAddress = BuildBranchAddress(branch),
//                 CompanyAddress1=branch.address1 ?? string.Empty,
//                 CompanyAddress2 = branch.address2 ?? string.Empty,
//                 CompanyTel = branch != null && !string.IsNullOrWhiteSpace(branch.phone)
//                     ? $"TEL: {branch.phone}"
//                     : string.Empty,
//                 CompanyEmail = branch?.email ?? string.Empty,

//                 MasterAirWaybillNo = mawbNo ?? string.Empty,
//                 DestinationAirport = FormatDestinationAirport(destPort, consol.con_destination),

//                 FlightNo = GetFlightNo(consol),
//                 FlightDate = flightDate,

//                 MemberName = company?.name ?? branch?.branch_name ?? string.Empty,
//                 MemberAddress = BuildBranchAddress(branch),
//                 MemberTel = branch != null && !string.IsNullOrWhiteSpace(branch.phone)
//                     ? $"TEL: {branch.phone}"
//                     : string.Empty,
//                 MemberFax = branch != null && !string.IsNullOrWhiteSpace(branch.fax)
//                     ? $"FAX: {branch.fax}"
//                     : string.Empty,

//                 ConsignedToName = consignedToName ?? string.Empty,
//                 ConsignedToAddress = consignedToAddress,
//                 ConsignedToTel = !string.IsNullOrWhiteSpace(consignedToTel)
//                     ? $"TEL: {consignedToTel}"
//                     : string.Empty,
//                 ConsignedToFax = !string.IsNullOrWhiteSpace(consignedToFax)
//                     ? $"FAX: {consignedToFax}"
//                     : string.Empty,
//                 ConsignedToVat = consignedToVat,

//                 HawbRows = hawbRows,

//                 TotalPackages = totalPkgs.ToString(CultureInfo.InvariantCulture),
//                 TotalWeight = totalWt.ToString("0.0", CultureInfo.InvariantCulture)
//             };

//             #region
//             //if (!string.IsNullOrWhiteSpace(consol.con_receiving_forwarder_address))
//             //{
//             //    var orgAddr = repositoryService.OrgAddressRepository.GetAllReadonly()
//             //        .FirstOrDefault(x => x.pk == consol.con_receiving_forwarder_address);
//             //    if (orgAddr != null)
//             //    {
//             //        consignedToName = orgAddr.company_name;
//             //        consignedToAddress = BuildMultiLineAddress(
//             //            orgAddr.address1, orgAddr.address2, orgAddr.address3,
//             //            orgAddr.city, orgAddr.state, orgAddr.postal_code, orgAddr.country_code);
//             //        consignedToTel = orgAddr.phone;
//             //        consignedToFax = orgAddr.fax;
//             //    }
//             //}

//             //var cslLinks = repositoryService.CslConShipRepository.GetAllReadonly()
//             //    .Where(x => x.csl_consol == consol.pk)
//             //    .ToList();
//             //var shipmentPks = cslLinks.Select(x => x.csl_shipment).Distinct().ToList();

//             //var shipments = repositoryService.ShpShipmentRepository.GetAllReadonly()
//             //    .Where(x => shipmentPks.Contains(x.pk))
//             //    .ToList();

//             //var docDataList = repositoryService.JobDocDataRepository.GetAllReadonly()
//             //    .Where(x => x.parent_table == "SHP" && shipmentPks.Contains(x.related_key))
//             //    .ToList();
//             //var docDataMap = docDataList
//             //    .GroupBy(x => x.related_key)
//             //    .ToDictionary(
//             //        g => g.Key,
//             //        g => g.OrderByDescending(d => d.CreationTime)
//             //              .ThenByDescending(d => d.Id)
//             //              .First());

//             //var hawbRows = BuildHawbRows(shipments, docDataMap);

//             //int totalPkgs = 0;
//             //decimal totalWt = 0m;
//             //foreach (var row in hawbRows)
//             //{
//             //    if (int.TryParse(row.Packages, out var p)) totalPkgs += p;
//             //    if (decimal.TryParse(row.Weight, out var w)) totalWt += w;
//             //}

//             //var flightDate = FormatFlightDate(consol.con_etd);

//             //return new AirManifestPdfTemplateDto
//             //{
//             //    LogoDataUri = GetBranchLogoDataUri(repositoryService, session,contentRootPath),
//             //    CompanyName = company?.name ?? string.Empty,
//             //    CompanyAddress = BuildBranchAddress(branch),
//             //    CompanyTel = branch != null ? $"TEL: {branch.phone}" : string.Empty,
//             //    CompanyEmail = branch?.email ?? string.Empty,

//             //    MasterAirWaybillNo = mawbNo ?? string.Empty,
//             //    DestinationAirport = FormatDestinationAirport(destPort),

//             //    FlightNo = consol.con_vessel ?? string.Empty,
//             //    FlightDate = flightDate,

//             //    MemberName = company?.name ?? branch?.branch_name ?? string.Empty,
//             //    MemberAddress = BuildBranchAddress(branch),
//             //    MemberTel = branch != null ? $"TEL: {branch.phone}" : string.Empty,
//             //    MemberFax = branch != null ? $"FAX: {branch.fax}" : string.Empty,

//             //    ConsignedToName = consignedToName ?? string.Empty,
//             //    ConsignedToAddress = consignedToAddress,
//             //    ConsignedToTel = !string.IsNullOrWhiteSpace(consignedToTel) ? $"TEL: {consignedToTel}" : string.Empty,
//             //    ConsignedToFax = !string.IsNullOrWhiteSpace(consignedToFax) ? $"FAX: {consignedToFax}" : string.Empty,
//             //    ConsignedToVat = consignedToVat,

//             //    HawbRows = hawbRows,

//             //    TotalPackages = totalPkgs.ToString(),
//             //    TotalWeight = totalWt.ToString("0.0")
//             //};
//             #endregion

//         }

//         internal static List<AirManifestHawbRow> BuildHawbRows(
//             List<SHP_SHIPMENT> shipments,
//             Dictionary<string, JOB_DOC_DATA> docDataMap)
//         {
//             var rows = new List<AirManifestHawbRow>();

//             foreach (var shp in shipments)
//             {
//                 docDataMap.TryGetValue(shp.pk, out var docData);

//                 var hawbNo = docData?.housebill_number;
//                 if (string.IsNullOrWhiteSpace(hawbNo))
//                     hawbNo = shp.shp_house_bill;

//                 var commodity = docData?.goods_description;
//                 if (string.IsNullOrWhiteSpace(commodity))
//                     commodity = shp.shp_goods_description;

//                 var woodDecl = string.Empty;
//                 if (docData == null || docData.wooden != "Y")
//                     woodDecl = WoodPackingDeclarationText;

//                 var shipper = docData?.shipper_address_desc ?? string.Empty;

//                 var consignee = BuildConsigneeDisplay(docData);

//                 rows.Add(new AirManifestHawbRow
//                 {
//                     HawbNo = hawbNo ?? string.Empty,
//                     Packages = (shp.shp_outer_packs ?? shp.shp_total_package_count)?.ToString() ?? string.Empty,
//                     Weight = shp.shp_actual_weight?.ToString("0.0") ?? string.Empty,
//                     Commodity = commodity ?? string.Empty,
//                     WoodPackingDeclaration = woodDecl,
//                     ShipperNameAddress = shipper,
//                     ConsigneeNameAddress = consignee
//                 });
//             }

//             return rows;
//         }

//         private static string BuildConsigneeDisplay(JOB_DOC_DATA docData)
//         {
//             if (docData == null) return string.Empty;

//             var sb = new StringBuilder();
//             if (!string.IsNullOrWhiteSpace(docData.consignee_address_desc))
//                 sb.Append(docData.consignee_address_desc);

//             if (!string.IsNullOrWhiteSpace(docData.consignee_phone)
//                 && (docData.consignee_address_desc == null
//                     || !docData.consignee_address_desc.Contains(docData.consignee_phone)))
//             {
//                 sb.Append($"\nTEL: {docData.consignee_phone}");
//             }

//             if (!string.IsNullOrWhiteSpace(docData.consignee_email)
//                 && (docData.consignee_address_desc == null
//                     || !docData.consignee_address_desc.Contains(docData.consignee_email)))
//             {
//                 sb.Append($"   EMAIL: {docData.consignee_email}");
//             }

//             return sb.ToString();
//         }

//         private static string BuildBranchAddress(SYS_BRANCH branch)
//         {
//             if (branch == null) return string.Empty;

//             var parts = new[]
//             {
//                 branch.address1, branch.address2, branch.address3,
//                 branch.city, branch.state, branch.country_code
//             };

//             return string.Join(", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
//         }

//         private static string BuildMultiLineAddress(
//             string addr1, string addr2, string addr3,
//             string city, string state, string postalCode, string countryCode)
//         {
//             var parts = new[] { addr1, addr2, addr3 }
//                 .Where(p => !string.IsNullOrWhiteSpace(p));

//             var cityLine = string.Join(", ",
//                 new[] { city, state, postalCode, countryCode }
//                     .Where(p => !string.IsNullOrWhiteSpace(p)));

//             var lines = parts.ToList();
//             if (!string.IsNullOrWhiteSpace(cityLine))
//                 lines.Add(cityLine);

//             return string.Join("\n", lines);
//         }

//         private static string FormatDestinationAirport(RL_PORT_CODE port)
//         {
//             if (port == null) return string.Empty;

//             var name = port.rl_port_name ?? string.Empty;
//             var iata = port.rl_iata;

//             return string.IsNullOrWhiteSpace(iata) ? name : $"{name} ({iata})";
//         }

//         private static string FormatFlightDate(string etd)
//         {
//             if (string.IsNullOrWhiteSpace(etd)) return string.Empty;

//             if (DateTime.TryParse(etd, CultureInfo.InvariantCulture,
//                 DateTimeStyles.None, out var dt))
//             {
//                 return dt.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
//             }

//             return etd;
//         }

//         private static string BuildLogoDataUri(
//             IRepositoryService repositoryService, UserSessionInfoDto session)
//         {
//             var logoFileName = "Logo.png";

//             var branchInfo = repositoryService.SysBranchRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == session.branch_pk);

//             if (branchInfo == null && !string.IsNullOrWhiteSpace(session.branch_code))
//             {
//                 branchInfo = repositoryService.SysBranchRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.code == session.branch_code);
//             }

//             if (branchInfo != null)
//             {
//                 if (!string.IsNullOrWhiteSpace(branchInfo.invoice_logo))
//                 {
//                     logoFileName = Path.GetFileName(branchInfo.invoice_logo);
//                 }
//                 else if (!string.IsNullOrWhiteSpace(branchInfo.branch_logo))
//                 {
//                     logoFileName = Path.GetFileName(branchInfo.branch_logo);
//                 }
//             }

//             foreach (var root in GetCandidateRootPaths())
//             {
//                 var logoPath = Path.Combine(root, "PdfTemplates", "LogoImage", logoFileName);
//                 if (!File.Exists(logoPath))
//                 {
//                     logoPath = Path.Combine(root, "PdfTemplates", "LogoImage", "Logo.png");
//                 }

//                 if (!File.Exists(logoPath))
//                 {
//                     logoPath = Path.Combine(root, "PdfTemplates", "LogoImage", "logo.png");
//                 }

//                 if (!File.Exists(logoPath))
//                 {
//                     continue;
//                 }

//                 var fileBytes = File.ReadAllBytes(logoPath);
//                 var base64 = Convert.ToBase64String(fileBytes);
//                 return $"data:{GetImageContentType(logoPath)};base64,{base64}";
//             }

//             return string.Empty;
//         }

//         private static IEnumerable<string> GetCandidateRootPaths()
//         {
//             var current = Directory.GetCurrentDirectory();
//             if (!string.IsNullOrWhiteSpace(current))
//             {
//                 yield return current;
//             }

//             var baseDir = AppContext.BaseDirectory;
//             if (!string.IsNullOrWhiteSpace(baseDir))
//             {
//                 yield return baseDir;

//                 var dir = new DirectoryInfo(baseDir);
//                 for (var i = 0; i < 6 && dir != null; i++)
//                 {
//                     dir = dir.Parent;
//                     if (dir != null)
//                     {
//                         yield return dir.FullName;
//                     }
//                 }
//             }
//         }

//         private static string GetImageContentType(string filePath)
//         {
//             var ext = Path.GetExtension(filePath)?.ToLowerInvariant();
//             return ext switch
//             {
//                 ".jpg" or ".jpeg" => "image/jpeg",
//                 ".png" => "image/png",
//                 ".gif" => "image/gif",
//                 ".webp" => "image/webp",
//                 ".svg" => "image/svg+xml",
//                 _ => "application/octet-stream"
//             };
//         }


//         private static string GetBranchLogoDataUri(
//       IRepositoryService repositoryService,
//       UserSessionInfoDto session,
//       string contentRootPath)
//         {
//             var logoFileName = string.Empty;

//             if (session != null && !string.IsNullOrWhiteSpace(session.branch_code))
//             {
//                 var branchInfo = repositoryService.SysBranchRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.code == session.branch_code);

//                 if (branchInfo != null && !string.IsNullOrWhiteSpace(branchInfo.invoice_logo))
//                 {
//                     logoFileName = Path.GetFileName(branchInfo.invoice_logo);
//                 }
//             }

//             // 数据库没有查到 logo，就用默认 logo.png
//             if (string.IsNullOrWhiteSpace(logoFileName))
//             {
//                 logoFileName = "PDF_CON_000001.png";
//             }

//             var logoFullPath = Path.Combine(
//                 contentRootPath,
//                 "PdfTemplates",
//                 "LogoImage",
//                 logoFileName);

//             // 如果数据库配置的 logo 文件不存在，也回退到默认 logo.png
//             if (!File.Exists(logoFullPath))
//             {
//                 logoFullPath = Path.Combine(
//                     contentRootPath,
//                     "PdfTemplates",
//                     "LogoImage",
//                     "logo.png");
//             }

//             // 如果默认 logo.png 也不存在，返回空，避免 PDF 生成直接报错
//             if (!File.Exists(logoFullPath))
//             {
//                 return string.Empty;
//             }

//             var fileBytes = File.ReadAllBytes(logoFullPath);
//             var base64 = Convert.ToBase64String(fileBytes);
//             var contentType = GetImageContentType(logoFullPath);

//             return $"data:{contentType};base64,{base64}";
//         }

//         private static string GetMasterAirWaybillNo(
//     IRepositoryService repositoryService,
//     CON_CONSOL consol)
//         {
//             if (consol == null)
//                 return string.Empty;

//             if (!string.IsNullOrWhiteSpace(consol.con_master_bill_num))
//                 return consol.con_master_bill_num;

//             var jobMawb = repositoryService.JobMawbRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.mwb_con_pk == consol.pk && x.is_active == 1);

//             if (jobMawb == null)
//                 return string.Empty;

//             var prefix = jobMawb.mwb_prefix?.Trim();
//             var number = jobMawb.mwb_number?.Trim();

//             if (!string.IsNullOrWhiteSpace(prefix) && !string.IsNullOrWhiteSpace(number))
//                 return $"{prefix}-{number}";

//             if (!string.IsNullOrWhiteSpace(number))
//                 return number;

//             return prefix ?? string.Empty;
//         }

//         private sealed class ConsolShipmentResult
//         {
//             public List<string> ShipmentPks { get; set; } = new List<string>();

//             public List<SHP_SHIPMENT> Shipments { get; set; } = new List<SHP_SHIPMENT>();
//         }

//         private static ConsolShipmentResult GetShipmentsByConsol(
//             IRepositoryService repositoryService,
//             string consolPk)
//         {
//             var result = new ConsolShipmentResult();

//             if (string.IsNullOrWhiteSpace(consolPk))
//                 return result;

//             var cslLinks = repositoryService.CslConShipRepository.GetAllReadonly()
//                 .Where(x => x.csl_consol == consolPk)
//                 .OrderBy(x => x.Id)
//                 .ToList();

//             var shipmentPkOrder = cslLinks
//                 .Where(x => !string.IsNullOrWhiteSpace(x.csl_shipment))
//                 .Select((x, index) => new
//                 {
//                     ShipmentPk = x.csl_shipment,
//                     Index = index
//                 })
//                 .GroupBy(x => x.ShipmentPk)
//                 .ToDictionary(
//                     g => g.Key,
//                     g => g.Min(x => x.Index));

//             var shipmentPks = shipmentPkOrder.Keys.ToList();

//             if (!shipmentPks.Any())
//                 return result;

//             var shipments = repositoryService.ShpShipmentRepository.GetAllReadonly()
//                 .Where(x => shipmentPks.Contains(x.pk))
//                 .ToList()
//                 .OrderBy(x => shipmentPkOrder.ContainsKey(x.pk)
//                     ? shipmentPkOrder[x.pk]
//                     : int.MaxValue)
//                 .ToList();

//             result.ShipmentPks = shipmentPks;
//             result.Shipments = shipments;

//             return result;
//         }

//         private static Dictionary<string, JOB_DOC_DATA> GetLatestJobDocDataMap(
//     IRepositoryService repositoryService,
//     List<string> shipmentPks)
//         {
//             if (shipmentPks == null || !shipmentPks.Any())
//                 return new Dictionary<string, JOB_DOC_DATA>();

//             var docDataList = repositoryService.JobDocDataRepository.GetAllReadonly()
//                 .Where(x =>
//                     x.parent_table == "SHP" &&
//                     shipmentPks.Contains(x.related_key))
//                 .ToList();

//             return docDataList
//                 .Where(x => !string.IsNullOrWhiteSpace(x.related_key))
//                 .GroupBy(x => x.related_key)
//                 .ToDictionary(
//                     g => g.Key,
//                     g => g.OrderByDescending(d => d.CreationTime)
//                           .ThenByDescending(d => d.Id)
//                           .First());
//         }

//         private static string FormatDestinationAirport(RL_PORT_CODE port, string fallbackCode)
//         {
//             if (port == null)
//                 return fallbackCode ?? string.Empty;

//             var name = port.rl_port_name ?? string.Empty;
//             var iata = port.rl_iata;

//             if (string.IsNullOrWhiteSpace(name))
//                 return iata ?? fallbackCode ?? string.Empty;

//             return string.IsNullOrWhiteSpace(iata)
//                 ? name
//                 : $"{name} ({iata})";
//         }

//         private static string GetFlightNo(CON_CONSOL consol)
//         {
//             if (consol == null) return string.Empty;

//             // 如果空运航班号实际存在 voyage，优先用 voyage
//             if (!string.IsNullOrWhiteSpace(consol.con_voyage))
//                 return consol.con_voyage;

//             // 临时兼容旧逻辑
//             if (!string.IsNullOrWhiteSpace(consol.con_vessel))
//                 return consol.con_vessel;

//             return string.Empty;
//         }


//     }
// }
