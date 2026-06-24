// using Microsoft.AspNetCore.Hosting;
// using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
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

// namespace SjcEBooking.Application.Pdf.Shipment
// {
//     internal static class OceanManifestPdfTemplateFactory
//     {
//         public static OceanManifestPdfTemplateDto Build(
//             IRepositoryService repositoryService,
//             CON_CONSOL consol,
//             UserSessionInfoDto session, IWebHostEnvironment webHostEnvironment)
//         {
//             //测试
//             //session.user_id = 1;
//             //session.branch_pk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";
//             //session.company_pk = "03325E9C-785C-49EE-9459-4F6A10C5FED6";
//             var branch = repositoryService.SysBranchRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == session.branch_pk);
//             var company = repositoryService.SysCompanyRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == session.company_pk);

//             var cslLinks = repositoryService.CslConShipRepository.GetAllReadonly()
//                             .Where(x => x.csl_consol == consol.pk)
//                             .OrderBy(x => x.Id)
//                             .ToList();

//             var shipmentPks = cslLinks
//                             .Where(x => !string.IsNullOrWhiteSpace(x.csl_shipment))
//                             .Select(x => x.csl_shipment)
//                             .Distinct()
//                             .ToList();

//             var shipmentPkOrder = cslLinks.Where(x => !string.IsNullOrWhiteSpace(x.csl_shipment))
//                                   .Select((x, index) => new { x.csl_shipment, index })
//                                   .GroupBy(x => x.csl_shipment)
//                                   .ToDictionary(g => g.Key, g => g.Min(x => x.index));

//             var shipments = repositoryService.ShpShipmentRepository.GetAllReadonly()
//                             .Where(x => shipmentPks.Contains(x.pk))
//                             .ToList()
//                             .OrderBy(x => shipmentPkOrder.ContainsKey(x.pk) ? shipmentPkOrder[x.pk] : int.MaxValue)
//                             .ToList();

//             var containers = repositoryService.CtrContainerRepository.GetAllReadonly()
//      .Where(x =>
//          x.ctr_consol == consol.pk &&
//          x.ctr_is_active == 1)
//      .ToList();

//             var containerNumbers = containers
//     .Where(x => !string.IsNullOrWhiteSpace(x.ctr_container_num))
//     .Select(x => x.ctr_container_num.Trim())
//     .Distinct()
//     .ToList();


//             var packings = repositoryService.PacJobPackingRepository.GetAllReadonly()
//                 .Where(x =>
//                     x.pac_is_active == 1 &&
//                     !string.IsNullOrWhiteSpace(x.pac_container_num) &&
//                     containerNumbers.Contains(x.pac_container_num))
//                 .ToList();

//             var routings = repositoryService.RoutingRepository.GetAllReadonly()
//                 .Where(x => x.routing_parent_pk == consol.pk)
//                 .OrderBy(x => x.routing_leg_order)
//                 .ToList();

//             var docDataList = repositoryService.JobDocDataRepository.GetAllReadonly()
//                 .Where(x => x.parent_table == "SHP" && shipmentPks.Contains(x.related_key))
//                 .ToList();

//             var docDataMap = docDataList
//                 .GroupBy(x => x.related_key)
//                 .ToDictionary(
//                     g => g.Key,
//                     g => g.OrderByDescending(d => d.CreationTime)
//                           .ThenByDescending(d => d.Id)
//                           .First());

//             var portCodes = repositoryService.RlPortCodeRepository.GetAllReadonly().ToList();

//             //当code不是唯一的时候，会报错，修改成，即使有多个code也只取一条
//             //var portCodeMap = portCodes.ToDictionary(p => p.rl_code, StringComparer.OrdinalIgnoreCase);

//             var portCodeMap = portCodes.Where(p => !string.IsNullOrWhiteSpace(p.rl_code))
//                              .GroupBy(p => p.rl_code, StringComparer.OrdinalIgnoreCase)
//                              .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

//             var totals = BuildCTRTotals(containers, shipments);
//             //var totals = BuildTotals(consol, shipments);
//             var totalSpecs = BuildCoverNoteTotals(consol, containers, shipments);
//             var routingRows = BuildRoutingRows(repositoryService,routings, portCodeMap, consol);

//             var containerRows = BuildContainerRows(containers, packings);
//             //var containerRows = BuildPackRows(repositoryService, shipments);
//             var shipmentRows = BuildShipmentRows(shipments, docDataMap, portCodeMap, repositoryService, consol);

//             var totalPages = ApplySeaManifestShipmentPageBreaks(
//                 shipmentRows,
//                 routingRows,
//                 containerRows);

//             //var TotalPages = totalPages;


//             var chargeableWeight = Math.Max(totals.volume, totals.weight / 1000m);

//             var overseasAgent = BuildImportAgentInfo(repositoryService, consol);
//             var ImportAgent = BuildAgentDto(overseasAgent);

//             return new OceanManifestPdfTemplateDto
//             {
//                 LogoDataUri = BuildLogoDataUri(repositoryService, session),
//                 CompanyName = company?.name ?? string.Empty,
//                 CompanyAddress = BuildBranchAddress(branch),
//                 CompanyAddress1 = branch.address1 ?? string.Empty,
//                 CompanyAddress2 = branch.address2 ?? string.Empty,
//                 CompanyTel = branch?.phone ?? string.Empty,
//                 CompanyFax = branch?.fax ?? string.Empty,
//                 ConsolNumber = consol.con_unique_consign_ref ?? string.Empty,
//                 OceanBillOfLading = consol.con_master_bill_num ?? string.Empty,
//                 GeneratedDateTime = FormatDateTime(DateTime.Now),
//                 PrintedBy = session.full_name ?? string.Empty,

//                 ExportAgentInfo = BuildExportAgentInfo(repositoryService, consol, branch),
//                 ImportAgentInfo = BuildImportAgentInfoStr(repositoryService, consol),
//                 ImportAgent = ImportAgent,
//                 DepartureCfsInfo = BuildDepartureCfsInfo(repositoryService, consol),

//                 //TotalWeight = totals.weight.ToString("0.0", CultureInfo.InvariantCulture),
//                 //TotalVolume = totals.volume.ToString("0.000", CultureInfo.InvariantCulture),
//                 //TotalPackages = $"{totals.packages} PKG",
//                 //ChargeableWeight = chargeableWeight.ToString("0.000", CultureInfo.InvariantCulture),

//                 TotalWeight = totalSpecs.TotalWeight,
//                 TotalVolume = totalSpecs.TotalVolume,
//                 TotalPackages = $"{totalSpecs.TotalOuterPackages} PKG",
//                 ChargeableWeight = totalSpecs.TotalChargeable,

//                 Carrier = consol.con_carrier ?? string.Empty,
//                 CustomsEntryNumber = consol.con_customs_reference ?? string.Empty,
//                 MasterFreight = consol.con_prepaid_collect ?? string.Empty,

//                 OriginPort = FormatPortDisplay(consol.con_load_port, portCodeMap),
//                 OriginEtd = FormatDate(consol.con_etd),
//                 DestinationPort = FormatPortDisplay(consol.con_discharge_port, portCodeMap),
//                 DestinationEta = FormatDate(consol.con_eta),
//                 CarrierBookingReference = consol.con_booking_reference ?? string.Empty,
//                 AgentsReference = consol.con_agents_reference ?? string.Empty,
//                 LastForeignPort = consol.con_last_foreign_port ?? string.Empty,

//                 RoutingRows = routingRows,
//                 ContainerRows = containerRows,
//                 ShipmentRows = shipmentRows,

//                 TotalPages = totalPages
//             };
//         }

//         private static (decimal weight, decimal volume, int packages) BuildCTRTotals(List<CTR_CONTAINER> containers
//             , List<SHP_SHIPMENT> shipments)
//         {
//             //decimal weight = 0m;
//             //decimal volume = 0m;
//             //int packages = 0;

//             //foreach (var ctr in containers)
//             //{
//             //    weight += ctr.ctr_gross_weight ?? 0m;
//             //    volume += ctr.ctr_volume ?? 0m;
//             //    packages += ctr.ctr_pack_count ?? 0;
//             //}

//             //return (weight, volume, packages);

//             decimal weight = 0m;
//             decimal volume = 0m;
//             int packages = 0;

//             if (containers != null && containers.Any())
//             {
//                 foreach (var ctr in containers)
//                 {
//                     weight += ctr.ctr_gross_weight ?? 0m;
//                     volume += ctr.ctr_volume ?? 0m;
//                     packages += ctr.ctr_pack_count ?? 0;
//                 }

//                 return (weight, volume, packages);
//             }

//             if (shipments != null)
//             {
//                 foreach (var shp in shipments)
//                 {
//                     weight += shp.shp_actual_weight ?? 0m;
//                     volume += shp.shp_actual_volume ?? 0m;
//                     packages += shp.shp_outer_packs ?? shp.shp_total_package_count ?? 0;
//                 }
//             }

//             return (weight, volume, packages);
//         }

//         private static (decimal weight, decimal volume, int packages) BuildTotals(
//     CON_CONSOL consol,
//     List<SHP_SHIPMENT> shipments)
//         {
//             var shipmentWeight = shipments?.Sum(x => x.shp_actual_weight ?? 0m) ?? 0m;
//             var shipmentVolume = shipments?.Sum(x => x.shp_actual_volume ?? 0m) ?? 0m;
//             var shipmentPackages = shipments?.Sum(x =>
//                 x.shp_outer_packs ?? x.shp_total_package_count ?? 0) ?? 0;

//             var weight = consol != null &&
//                          consol.con_total_gw.HasValue &&
//                          consol.con_total_gw.Value > 0
//                 ? consol.con_total_gw.Value
//                 : shipmentWeight;

//             var volume = consol != null &&
//                          consol.con_total_cbm.HasValue &&
//                          consol.con_total_cbm.Value > 0
//                 ? consol.con_total_cbm.Value
//                 : shipmentVolume;

//             var packages = consol != null &&
//                            consol.con_total_packs.HasValue &&
//                            consol.con_total_packs.Value > 0
//                 ? consol.con_total_packs.Value
//                 : shipmentPackages;

//             return (weight, volume, packages);
//         }

//         private static List<OceanManifestRoutingRow> BuildRoutingRows(IRepositoryService repositoryService,
//             List<ROUTING> routings,
//             Dictionary<string, RL_PORT_CODE> portCodeMap, CON_CONSOL consol)
//         {
//             var rows = new List<OceanManifestRoutingRow>();

//             foreach (var routing in routings)
//             {
//                 var vesselInfo = BuildVesselInfo(routing);
//                 var loadPort = routing.routing_load_port ?? string.Empty;
//                 var dischargePort = routing.routing_discharge_port ?? string.Empty;

//                 var vessel = repositoryService.VesselListRepository.GetAllReadonly()
//              .Where(x => x.vessel_name == consol.con_vessel)
//              .Where(x => x.is_active == 1).FirstOrDefault();
//                 string imoValue = string.Empty;
//                 if (vessel != null)
//                 {
//                     imoValue = vessel.vessel_name ?? string.Empty;
//                 }
//                 rows.Add(new OceanManifestRoutingRow
//                 {
//                     Mode = routing.routing_transport_mode ?? "SEA",
//                     VesselVoyageImo = string.IsNullOrEmpty(vesselInfo)? SafeJoin(" / ", consol.con_vessel, consol.con_voyage, imoValue): vesselInfo,
//                     Carrier = routing.routing_carrier ?? consol.con_carrier,
//                     LoadPort = loadPort,
//                     DischargePort = dischargePort,
//                     Etd = FormatDate(routing.routing_etd),
//                     Eta = FormatDate(routing.routing_eta)
//                 });
//             }

//             return rows;
//         }
//         private static List<OceanManifestContainerRow> BuildContainerRows(List<CTR_CONTAINER> containers, List<PAC_JOB_PACKING> packings)
//         {
//             var rows = new List<OceanManifestContainerRow>();

//             if (containers == null || !containers.Any())
//                 return rows;

//             packings ??= new List<PAC_JOB_PACKING>();

//             foreach (var ctr in containers)
//             {
//                 var containerNo = ctr.ctr_container_num?.Trim();

//                 var matchedPackings = packings
//                     .Where(x =>
//                         !string.IsNullOrWhiteSpace(containerNo) &&
//                         !string.IsNullOrWhiteSpace(x.pac_container_num) &&
//                         string.Equals(
//                             x.pac_container_num.Trim(),
//                             containerNo,
//                             StringComparison.OrdinalIgnoreCase))
//                     .ToList();

//                 var totalGrossWeight = matchedPackings.Sum(x => x.pac_gross_weight ?? 0m);
//                 var totalVolume = matchedPackings.Sum(x => x.pac_actual_volume ?? 0m);
//                 var totalPackages = matchedPackings.Sum(x => x.pac_package_count ?? 0);

//                 var firstPacking = matchedPackings.FirstOrDefault();

//                 rows.Add(new OceanManifestContainerRow
//                 {
//                     // 从 ctr_container 取柜号和封条
//                     ContainerNumber = ctr.ctr_container_num ?? string.Empty,
//                     SealNumber = ctr.ctr_seal_num ?? string.Empty,

//                     // TYPE 优先取 ctr_container，没有再取 pac_job_packing
//                     ContainerType = FirstNotEmpty(
//                         ctr.ctr_type,
//                         firstPacking?.pac_container_type),

//                     // TARE 如果 ctr_container 没值，就会显示空
//                     TareWeight = FormatMeasure(
//                         ctr.ctr_tare_weight,
//                         null),

//                     // 目前没有可靠字段计算 NET，先留空
//                     NetWeight = string.Empty,

//                     // 相同 container no 的 packing gross weight 加总
//                     GrossWeight = matchedPackings.Any()
//                         ? FormatMeasure(totalGrossWeight, firstPacking?.pac_weight_unit)
//                         : string.Empty,

//                     // 相同 container no 的 packing volume 加总
//                     Volume = matchedPackings.Any()
//                         ? FormatMeasure(totalVolume, firstPacking?.pac_actual_volume_uom)
//                         : string.Empty,

//                     // 相同 container no 的 package count 加总
//                     Packages = matchedPackings.Any()
//                         ? FormatInt(
//                             totalPackages,
//                             FirstNotEmpty(firstPacking?.pac_pack_type_desc, firstPacking?.pac_pack_type))
//                         : string.Empty
//                 });
//             }

//             return rows;
//         }

//         private static List<OceanManifestContainerRow> BuildContainerPacRows(
//     IRepositoryService repositoryService,
//     List<CTR_CONTAINER> containers,
//     List<SHP_SHIPMENT> shipments)
//         {
//             var rows = new List<OceanManifestContainerRow>();

//             if (containers != null && containers.Any())
//             {
//                 foreach (var ctr in containers)
//                 {
//                     var grossWeight = ctr.ctr_gross_weight ?? 0m;
//                     var tareWeight = ctr.ctr_tare_weight ?? 0m;
//                     var netWeight = grossWeight - tareWeight;

//                     rows.Add(new OceanManifestContainerRow
//                     {
//                         ContainerNumber = ctr.ctr_container_num ?? string.Empty,
//                         SealNumber = ctr.ctr_seal_num ?? string.Empty,
//                         ContainerType = ctr.ctr_type ?? string.Empty,

//                         TareWeight = FormatMeasure(ctr.ctr_tare_weight, null),
//                         NetWeight = FormatMeasure(netWeight, ctr.ctr_gross_weight_uom),
//                         GrossWeight = FormatMeasure(ctr.ctr_gross_weight, ctr.ctr_gross_weight_uom),
//                         Volume = FormatMeasure(ctr.ctr_volume, ctr.ctr_volume_uom),
//                         Packages = FormatInt(ctr.ctr_pack_count, FirstNotEmpty(ctr.ctr_pack_type_desc, ctr.ctr_pack_type))
//                     });
//                 }

//                 return rows;
//             }

//             var shipmentPks = shipments?
//                 .Where(x => !string.IsNullOrWhiteSpace(x.pk))
//                 .Select(x => x.pk)
//                 .Distinct()
//                 .ToList() ?? new List<string>();

//             if (!shipmentPks.Any())
//                 return rows;

//             var packs = repositoryService.PacJobPackingRepository.GetAllReadonly()
//                 .Where(x =>
//                     shipmentPks.Contains(x.pac_shp) &&
//                     x.pac_is_active == 1)
//                 .OrderBy(x => x.pac_container_packing_order)
//                 .ThenBy(x => x.Id)
//                 .ToList();

//             foreach (var pac in packs)
//             {
//                 rows.Add(new OceanManifestContainerRow
//                 {
//                     ContainerNumber = pac.pac_container_num ?? string.Empty,
//                     SealNumber = pac.pac_seal_num ?? string.Empty,
//                     ContainerType = pac.pac_container_type ?? string.Empty,

//                     TareWeight = string.Empty,
//                     NetWeight = string.Empty,
//                     GrossWeight = FormatMeasure(pac.pac_gross_weight, pac.pac_weight_unit),
//                     Volume = FormatMeasure(pac.pac_actual_volume, pac.pac_actual_volume_uom),
//                     Packages = FormatInt(pac.pac_package_count, FirstNotEmpty(pac.pac_pack_type_desc, pac.pac_pack_type))
//                 });
//             }

//             return rows;
//         }
//         private static string FirstNotEmpty(params string[] values)
//         {
//             if (values == null)
//                 return string.Empty;

//             foreach (var value in values)
//             {
//                 if (!string.IsNullOrWhiteSpace(value))
//                     return value;
//             }

//             return string.Empty;
//         }
//         private static List<OceanManifestShipmentRow> BuildShipmentRows(
//         List<SHP_SHIPMENT> shipments,
//         Dictionary<string, JOB_DOC_DATA> docDataMap,
//         Dictionary<string, RL_PORT_CODE> portCodeMap,
//         IRepositoryService repositoryService,
//         CON_CONSOL consol)
//         {
//             var rows = new List<OceanManifestShipmentRow>();

//             if (shipments == null || !shipments.Any())
//                 return rows;

//             docDataMap ??= new Dictionary<string, JOB_DOC_DATA>();
//             foreach (var shp in shipments)
//             {
//                 docDataMap.TryGetValue(shp.pk, out var docData);

//                 var hblNo = docData?.housebill_number;
//                 if (string.IsNullOrWhiteSpace(hblNo))
//                     hblNo = shp.shp_house_bill;

//                 var weight = shp.shp_actual_weight ?? 0m;
//                 var volume = shp.shp_actual_volume ?? 0m;
//                 var packages = shp.shp_outer_packs ?? shp.shp_total_package_count ?? 0;

//                 var weightVolumePackage =
//                     $"{weight.ToString("0.000", CultureInfo.InvariantCulture)} KG / " +
//                     $"{volume.ToString("0.000", CultureInfo.InvariantCulture)} M3 / " +
//                     $"{packages.ToString(CultureInfo.InvariantCulture)} PKG";

//                 var shipperInfo = BuildShipperInfo(docData);
//                 var consigneeInfo = BuildConsigneeInfo(docData);

//                 var goodsDesc = docData?.goods_description;
//                 if (string.IsNullOrWhiteSpace(goodsDesc))
//                     goodsDesc = shp.shp_goods_description;

//                 var masterBillNo = docData?.masterbill_number;
//                 if (string.IsNullOrWhiteSpace(masterBillNo))
//                     masterBillNo = consol?.con_master_bill_num;

//                 rows.Add(new OceanManifestShipmentRow
//                 {
//                     HouseAirWaybillNo = hblNo ?? string.Empty,
//                     JobReference = shp.shp_consign_no ?? string.Empty,

//                     WeightVolumePackage = weightVolumePackage,

//                     Incoterms = shp.shp_inco ?? string.Empty,

//                     BoardOrigin = FormatPortDisplay(shp.shp_origin, portCodeMap),
//                     Destination = FormatPortDisplay(shp.shp_destination, portCodeMap),

//                     ShipperInfo = shipperInfo,
//                     ConsigneeInfo = consigneeInfo,

//                     ServiceLevel = shp.shp_service_level ?? string.Empty,

//                     MasterBillNo = masterBillNo,

//                     GoodsType = docData?.bill_type ?? string.Empty,
//                     GoodsDescription = goodsDesc ?? string.Empty,

//                     ShipperReference = docData?.ref_no ?? string.Empty,
//                     MarksAndNumbers = docData?.marks_nos ?? string.Empty,

//                     ReleaseInstructions = shp.shp_release_type ?? string.Empty
//                 });
//             }

//             return rows;
//         }

//         private static int ApplySeaManifestShipmentPageBreaks(
//     List<OceanManifestShipmentRow> shipmentRows,
//     List<OceanManifestRoutingRow> routingRows,
//     List<OceanManifestContainerRow> containerRows)
//         {
//             if (shipmentRows == null || shipmentRows.Count == 0)
//                 return 1;

//             // A4 landscape: 297mm x 210mm
//             // body .container padding 上下各 10mm，所以内容高度约 190mm
//             const decimal pageContentHeightMm = 190m;

//             // 第一页：顶部公司信息 + title bar + consol details + routing + container + shipment header
//             decimal firstPageUsedMm =
//                 18m +   // 顶部 Logo / Company / Meta
//                 10m +   // title bar
//                 6m +    // CONSOL DETAILS header
//                 52m +   // consol details grid
//                 7m +    // routing header
//                 EstimateSimpleTableHeightMm(routingRows?.Count ?? 0, rowHeightMm: 5m, headerHeightMm: 5m) +
//                 5m +    // container table margin-top
//                 EstimateSimpleTableHeightMm(containerRows?.Count ?? 0, rowHeightMm: 5m, headerHeightMm: 5m) +
//                 7m +    // SHIPMENT DETAILS header
//                 5m;     // shipment header table

//             decimal currentPageRemainMm = pageContentHeightMm - firstPageUsedMm;

//             var currentPage = 1;

//             if (currentPageRemainMm < 25m)
//             {
//                 currentPage++;
//                 currentPageRemainMm = pageContentHeightMm - EstimateShipmentPageTopMm();
//             }

//             for (var i = 0; i < shipmentRows.Count; i++)
//             {
//                 var row = shipmentRows[i];
//                 var estimatedHeightMm = EstimateSeaManifestShipmentRowHeightMm(row);

//                 row.PageBreakBefore = false;

//                 // 如果当前页放不下，并且不是第一条 shipment，则换页
//                 if (estimatedHeightMm > currentPageRemainMm && i > 0)
//                 {
//                     row.PageBreakBefore = true;
//                     currentPage++;

//                     currentPageRemainMm = pageContentHeightMm - EstimateShipmentPageTopMm();
//                 }

//                 row.PageNumber = currentPage;

//                 // 如果单条 shipment 高度超过一整页可用高度，只能让 PDF 自己拆
//                 if (estimatedHeightMm >= currentPageRemainMm)
//                 {
//                     currentPageRemainMm = 0m;
//                 }
//                 else
//                 {
//                     currentPageRemainMm -= estimatedHeightMm;
//                 }
//             }

//             return currentPage;
//         }

//         private static decimal EstimateSimpleTableHeightMm(
//             int rowCount,
//             decimal rowHeightMm,
//             decimal headerHeightMm)
//         {
//             if (rowCount <= 0)
//                 rowCount = 1;

//             return headerHeightMm + rowCount * rowHeightMm;
//         }

//         private static string BuildExportAgentInfo(
//             IRepositoryService repositoryService,
//             CON_CONSOL consol,
//             SYS_BRANCH branch)
//         {
//             if (branch == null) return string.Empty;

//             var sb = new StringBuilder();
//             sb.Append(branch.branch_name ?? branch.code ?? string.Empty);
//             if (!string.IsNullOrWhiteSpace(branch.address1))
//                 sb.Append($"\n{branch.address1}");
//             if (!string.IsNullOrWhiteSpace(branch.address2))
//                 sb.Append($"\n{branch.address2}");
//             if (!string.IsNullOrWhiteSpace(branch.city))
//                 sb.Append($"\n{branch.city}");
//             if (!string.IsNullOrWhiteSpace(branch.phone))
//                 sb.Append($"\nTEL: {branch.phone}");
//             if (!string.IsNullOrWhiteSpace(branch.fax))
//                 sb.Append($"\nFAX: {branch.fax}");

//             return sb.ToString();
//         }

//         private static ADD_JOB_ADDRESS BuildImportAgentInfo(
//       IRepositoryService repositoryService,
//       CON_CONSOL consol)
//         {
//             return repositoryService.AddJobAddressRepository.GetAllReadonly()
//              .FirstOrDefault(x =>
//           x.add_parent_id == consol.pk &&
//           x.add_parent_table_code == "CON" &&
//           x.add_is_active == 1 &&
//           x.add_address_type == "OVERSEAS_AGENT");
//         }
//         private static string BuildImportAgentInfoStr(
//             IRepositoryService repositoryService,
//             CON_CONSOL consol)
//         {
//             var overseasAgent = repositoryService.AddJobAddressRepository.GetAllReadonly()
//             .FirstOrDefault(x =>
//          x.add_parent_id == consol.pk &&
//          x.add_parent_table_code == "CON" &&
//          x.add_is_active == 1 &&
//          x.add_address_type == "OVERSEAS_AGENT");
//             return BuildAddJobAddressDisplay(overseasAgent);
//         }

//         private static string BuildDepartureCfsInfo(
//             IRepositoryService repositoryService,
//             CON_CONSOL consol)
//         {
//             return string.Empty;
//         }

//         private static OceanManifestAgentDto BuildAgentDto(ADD_JOB_ADDRESS address)
//         {
//             if (address == null)
//                 return new OceanManifestAgentDto();

//             return new OceanManifestAgentDto
//             {
//                 Contact = address.add_contact ?? string.Empty,
//                 CompanyName = address.add_address_name ?? string.Empty,
//                 Address1 = address.add_address1 ?? string.Empty,
//                 Address2 = address.add_address2 ?? string.Empty,
//                 Address3 = address.add_address3 ?? string.Empty,
//                 City = address.add_city ?? string.Empty,
//                 PostalCode = address.add_postal_code ?? string.Empty,
//                 State = address.add_state ?? string.Empty,
//                 CountryCode = address.add_country_code ?? string.Empty,
//                 Phone = address.add_phone ?? string.Empty,
//                 Fax = address.add_fax ?? string.Empty,
//                 Email = address.add_email ?? string.Empty,
//                 PortCode = address.add_port_code ?? string.Empty
//             };
//         }

//         private static string BuildShipperInfo(JOB_DOC_DATA docData)
//         {
//             if (docData == null) return string.Empty;

//             var sb = new StringBuilder();
//             if (!string.IsNullOrWhiteSpace(docData.shipper_name))
//                 sb.Append(docData.shipper_name);
//             else if (!string.IsNullOrWhiteSpace(docData.shipper_name_desc))
//                 sb.Append(docData.shipper_name_desc);

//             if (!string.IsNullOrWhiteSpace(docData.shipper_address_desc))
//                 sb.Append($"\n{docData.shipper_address_desc}");
//             else
//             {
//                 var addr = BuildMultiLineAddress(
//                     docData.shipper_address1, docData.shipper_address2, docData.shipper_address3,
//                     docData.shipper_city, docData.shipper_state, docData.shipper_postal, docData.shipper_country);
//                 if (!string.IsNullOrWhiteSpace(addr))
//                     sb.Append($"\n{addr}");
//             }

//             if (!string.IsNullOrWhiteSpace(docData.shipper_phone))
//                 sb.Append($"\nTEL: {docData.shipper_phone}");
//             if (!string.IsNullOrWhiteSpace(docData.shipper_fax))
//                 sb.Append($"\nFAX: {docData.shipper_fax}");

//             return sb.ToString();
//         }

//         private static string BuildConsigneeInfo(JOB_DOC_DATA docData)
//         {
//             if (docData == null) return string.Empty;

//             var sb = new StringBuilder();
//             if (!string.IsNullOrWhiteSpace(docData.consignee_name))
//                 sb.Append(docData.consignee_name);
//             else if (!string.IsNullOrWhiteSpace(docData.consignee_name_desc))
//                 sb.Append(docData.consignee_name_desc);

//             if (!string.IsNullOrWhiteSpace(docData.consignee_address_desc))
//                 sb.Append($"\n{docData.consignee_address_desc}");
//             else
//             {
//                 var addr = BuildMultiLineAddress(
//                     docData.consignee_address1, docData.consignee_address2, docData.consignee_address3,
//                     docData.consignee_city, docData.consignee_state, docData.consignee_postal, docData.consignee_country);
//                 if (!string.IsNullOrWhiteSpace(addr))
//                     sb.Append($"\n{addr}");
//             }

//             if (!string.IsNullOrWhiteSpace(docData.consignee_phone))
//                 sb.Append($"\nTEL: {docData.consignee_phone}");
//             if (!string.IsNullOrWhiteSpace(docData.consignee_fax))
//                 sb.Append($"\nFAX: {docData.consignee_fax}");

//             return sb.ToString();
//         }

//         private static string BuildOrgAddressDisplay(ORG_ADDRESS orgAddr)
//         {
//             var sb = new StringBuilder();
//             if (!string.IsNullOrWhiteSpace(orgAddr.company_name))
//                 sb.Append(orgAddr.company_name);

//             var addr = BuildMultiLineAddress(
//                 orgAddr.address1, orgAddr.address2, orgAddr.address3,
//                 orgAddr.city, orgAddr.state, orgAddr.postal_code, orgAddr.country_code);

//             if (!string.IsNullOrWhiteSpace(addr))
//                 sb.Append($"\n{addr}");

//             if (!string.IsNullOrWhiteSpace(orgAddr.phone))
//                 sb.Append($"\nTEL: {orgAddr.phone}");
//             if (!string.IsNullOrWhiteSpace(orgAddr.fax))
//                 sb.Append($"\nFAX: {orgAddr.fax}");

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

//             return string.Join("\n", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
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

//         private static string BuildVesselInfo(ROUTING routing)
//         {
//             var vessel = routing.routing_vessel ?? string.Empty;
//             var voyage = routing.routing_voyage_flight ?? string.Empty;

//             var parts = new[] { vessel, voyage }
//                 .Where(p => !string.IsNullOrWhiteSpace(p))
//                 .ToList();

//             return string.Join(" / ", parts);
//         }

//         private static string FormatPortDisplay(string portCode, Dictionary<string, RL_PORT_CODE> portCodeMap)
//         {
//             if (string.IsNullOrWhiteSpace(portCode)) return string.Empty;

//             if (portCodeMap.TryGetValue(portCode, out var portInfo) && portInfo != null)
//             {
//                 var name = portInfo.rl_port_name ?? string.Empty;
//                 return string.IsNullOrWhiteSpace(name) ? portCode : $"{portCode} = {name}";
//             }

//             return portCode;
//         }

//         private static string FormatDate(string dateStr)
//         {
//             if (string.IsNullOrWhiteSpace(dateStr)) return string.Empty;

//             if (DateTime.TryParse(dateStr, CultureInfo.InvariantCulture,
//                 DateTimeStyles.None, out var dt))
//             {
//                 return dt.ToString("dd-MMM-yy", CultureInfo.InvariantCulture);
//             }

//             return dateStr;
//         }

//         private static string FormatDateTime(DateTime dt)
//         {
//             return dt.ToString("dd-MMM-yy HH:mm", CultureInfo.InvariantCulture);
//         }

//         private static string BuildLogoDataUri(
//             IRepositoryService repositoryService, UserSessionInfoDto session)
//         {
//             var logoFileName = "PDF_SHP_000004.png";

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
//                     logoPath = Path.Combine(root, "PdfTemplates", "LogoImage", "PDF_SHP_000004.png");
//                 }

//                 if (!File.Exists(logoPath))
//                 {
//                     logoPath = Path.Combine(root, "PdfTemplates", "LogoImage", "PDF_SHP_000004.png");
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
//             var assemblyLocation = Path.GetDirectoryName(typeof(OceanManifestPdfTemplateFactory).Assembly.Location);
//             yield return assemblyLocation;
//             yield return AppDomain.CurrentDomain.BaseDirectory;
//             yield return Directory.GetCurrentDirectory();
//         }

//         private static string GetImageContentType(string filePath)
//         {
//             var ext = Path.GetExtension(filePath).ToLowerInvariant();
//             return ext switch
//             {
//                 ".png" => "image/png",
//                 ".jpg" or ".jpeg" => "image/jpeg",
//                 ".gif" => "image/gif",
//                 ".webp" => "image/webp",
//                 _ => "image/png"
//             };
//         }



//         private static List<OceanManifestContainerRow> BuildPackRows(
//     IRepositoryService repositoryService,
//     List<SHP_SHIPMENT> shipments)
//         {
//             var rows = new List<OceanManifestContainerRow>();

//             if (repositoryService == null || shipments == null || !shipments.Any())
//                 return rows;

//             var shipmentPks = shipments
//                 .Where(x => !string.IsNullOrWhiteSpace(x.pk))
//                 .Select(x => x.pk)
//                 .Distinct()
//                 .ToList();

//             if (!shipmentPks.Any())
//                 return rows;

//             var packs = repositoryService.PacJobPackingRepository.GetAllReadonly()
//                 .Where(x => shipmentPks.Contains(x.pac_shp))
//                 .ToList();

//             if (packs == null || !packs.Any())
//                 return rows;

//             foreach (var item in packs)
//             {
//                 rows.Add(new OceanManifestContainerRow
//                 {
//                     ContainerNumber = item.pac_container_num ?? string.Empty,
//                     SealNumber = item.pac_seal_num ?? string.Empty,
//                     ContainerType = item.pac_container_type ?? string.Empty,

//                     TareWeight = string.Empty,
//                     NetWeight = string.Empty,

//                     GrossWeight = FormatMeasure(item.pac_gross_weight, item.pac_weight_unit),
//                     Volume = FormatMeasure(item.pac_actual_volume, item.pac_actual_volume_uom),
//                     Packages = FormatInt(item.pac_package_count, item.pac_pack_type)
//                 });
//             }

//             return rows;
//         }


//         private static string FormatMeasure(decimal? value, string uom)
//         {
//             if (!value.HasValue)
//             {
//                 return string.Empty;
//             }

//             var text = value.Value.ToString("0.###", CultureInfo.InvariantCulture);
//             return string.IsNullOrWhiteSpace(uom) ? text : $"{text} {uom}";
//         }

//         private static string FormatInt(int? value, string unit)
//         {
//             if (!value.HasValue)
//             {
//                 return string.Empty;
//             }

//             return string.IsNullOrWhiteSpace(unit) ? value.Value.ToString(CultureInfo.InvariantCulture) : $"{value.Value.ToString(CultureInfo.InvariantCulture)} {unit}";
//         }

//         private static string FirstLineOrEmpty(string value)
//         {
//             if (string.IsNullOrWhiteSpace(value))
//             {
//                 return string.Empty;
//             }

//             return value.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)[0];
//         }
//         private static decimal EstimateSeaManifestShipmentRowHeightMm(
//     OceanManifestShipmentRow row)
//         {
//             if (row == null)
//                 return 22m;

//             // HOUSE 左侧固定标签大概 13 行，7.5pt 字体，约 36-40mm。
//             const decimal houseColumnMinHeightMm = 38m;

//             var shipperHeight = EstimateTextHeightMm(row.ShipperInfo, charsPerLine: 28, lineHeightMm: 3.2m);
//             var consigneeHeight = EstimateTextHeightMm(row.ConsigneeInfo, charsPerLine: 28, lineHeightMm: 3.2m);

//             var natureText =
//                 (row.ReleaseInstructions ?? string.Empty) + "\n" +
//                 (row.GoodsType ?? string.Empty) + "\n" +
//                 (row.GoodsDescription ?? string.Empty);

//             var natureHeight = EstimateTextHeightMm(natureText, charsPerLine: 34, lineHeightMm: 3.2m) + 12m;

//             var handlingText = row.MarksAndNumbers ?? string.Empty;
//             var handlingHeight = EstimateTextHeightMm(handlingText, charsPerLine: 36, lineHeightMm: 3.2m) + 18m;

//             var maxColumnHeight = new[]
//             {
//         houseColumnMinHeightMm,
//         shipperHeight,
//         consigneeHeight,
//         natureHeight,
//         handlingHeight
//     }.Max();

//             // 加上 border/padding 余量
//             return Math.Max(maxColumnHeight + 4m, 42m);
//         }

//         private static decimal EstimateTextHeightMm(
//             string text,
//             int charsPerLine,
//             decimal lineHeightMm)
//         {
//             if (string.IsNullOrWhiteSpace(text))
//                 return 0m;

//             var normalized = text.Replace("\r\n", "\n").Replace("\r", "\n");
//             var lines = normalized.Split('\n');

//             var estimatedLines = 0;

//             foreach (var line in lines)
//             {
//                 var length = string.IsNullOrWhiteSpace(line) ? 1 : line.Length;
//                 estimatedLines += Math.Max(1, (int)Math.Ceiling(length / (decimal)charsPerLine));
//             }

//             return estimatedLines * lineHeightMm;
//         }

//         private static string BuildAddJobAddressDisplay(ADD_JOB_ADDRESS address)
//         {
//             if (address == null)
//                 return string.Empty;

//             var lines = new List<string>();

//             if (!string.IsNullOrWhiteSpace(address.add_contact))
//                 lines.Add(address.add_contact);

//             if (!string.IsNullOrWhiteSpace(address.add_address_name))
//                 lines.Add(address.add_address_name);

//             if (!string.IsNullOrWhiteSpace(address.add_address1))
//                 lines.Add(address.add_address1);

//             if (!string.IsNullOrWhiteSpace(address.add_address2))
//                 lines.Add(address.add_address2);

//             if (!string.IsNullOrWhiteSpace(address.add_address3))
//                 lines.Add(address.add_address3);

//             var cityLine = string.Join(" ", new[]
//             {
//         address.add_city,
//         address.add_state,
//         address.add_postal_code
//     }.Where(x => !string.IsNullOrWhiteSpace(x)));

//             if (!string.IsNullOrWhiteSpace(cityLine))
//                 lines.Add(cityLine);

//             if (!string.IsNullOrWhiteSpace(address.add_country_code))
//                 lines.Add(address.add_country_code);

//             var phoneFaxParts = new List<string>();

//             if (!string.IsNullOrWhiteSpace(address.add_phone))
//                 phoneFaxParts.Add($"Phone: {address.add_phone}");

//             if (!string.IsNullOrWhiteSpace(address.add_fax))
//                 phoneFaxParts.Add($"Fax: {address.add_fax}");

//             if (phoneFaxParts.Any())
//                 lines.Add(string.Join("        ", phoneFaxParts));

//             if (!string.IsNullOrWhiteSpace(address.add_email))
//                 lines.Add($"Email: {address.add_email}");

//             return string.Join("\n", lines);
//         }

//         private static decimal EstimateShipmentPageTopMm()
//         {
//             return
//                 10m +   // title bar
//                 7m +    // SHIPMENT DETAILS section header
//                 5m;     // shipment header table
//         }

//         private static (string TotalOuterPackages, string TotalInnerPackages, string TotalWeight, string TotalVolume, string TotalChargeable)
// BuildCoverNoteTotals(
//    CON_CONSOL consol,
//    List<CTR_CONTAINER> containers,
//    List<SHP_SHIPMENT> shipments)
//         {
//             containers ??= new List<CTR_CONTAINER>();
//             shipments ??= new List<SHP_SHIPMENT>();

//             decimal weight = 0m;
//             decimal volume = 0m;
//             int packages = 0;

//             if (containers.Any())
//             {
//                 weight = containers.Sum(x => x.ctr_gross_weight ?? 0m);
//                 volume = containers.Sum(x => x.ctr_volume ?? 0m);
//                 packages = containers.Sum(x => x.ctr_pack_count ?? 0);
//             }
//             else
//             {
//                 weight = shipments.Sum(x => x.shp_actual_weight ?? 0m);
//                 volume = shipments.Sum(x => x.shp_actual_volume ?? 0m);
//                 packages = shipments.Sum(x => x.shp_outer_packs ?? x.shp_total_package_count ?? 0);
//             }

//             if (consol?.con_total_gw.HasValue == true && consol.con_total_gw.Value > 0)
//             {
//                 weight = consol.con_total_gw.Value;
//             }

//             if (consol?.con_total_cbm.HasValue == true && consol.con_total_cbm.Value > 0)
//             {
//                 volume = consol.con_total_cbm.Value;
//             }

//             if (consol?.con_total_packs.HasValue == true && consol.con_total_packs.Value > 0)
//             {
//                 packages = consol.con_total_packs.Value;
//             }

//             var chargeable = consol?.con_total_cw
//                 ?? consol?.con_consol_chargeable
//                 ?? Math.Max(volume, weight / 1000m);

//             return (
//                 packages.ToString(CultureInfo.InvariantCulture),
//                 "0",
//                 weight.ToString("0.###", CultureInfo.InvariantCulture),
//                 volume.ToString("0.###", CultureInfo.InvariantCulture),
//                 chargeable.ToString("0.###", CultureInfo.InvariantCulture)
//             );
//         }
//         private static string SafeJoin(string sep, params string[] values)
//         {
//             return string.Join(sep, values.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
//         }

//     }
// }
