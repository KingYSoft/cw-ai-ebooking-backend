// using Abp.Timing;
// using Microsoft.AspNetCore.Hosting;
// using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
// using SjcEBooking.Application.Pdf.Dto;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.ComponentModel;
// using System.Globalization;
// using System.IO;
// using System.Linq;

// namespace SjcEBooking.Application.Pdf.Consol
// {
//     public static class CoverNotePdfTemplateFactory
//     {
//         public static CoverNotePdfTemplateDto Build(
//             IRepositoryService repositoryService,
//             CON_CONSOL consol,
//             UserSessionInfoDto session, string contentRootPath)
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
//        .Where(x => x.csl_consol == consol.pk)
//        .OrderBy(x => x.Id)
//        .ToList();

//             var shipmentPks = cslLinks
//                 .Where(x => !string.IsNullOrWhiteSpace(x.csl_shipment))
//                 .Select(x => x.csl_shipment)
//                 .Distinct()
//                 .ToList();

//             var shipmentPkOrder = cslLinks
//                 .Where(x => !string.IsNullOrWhiteSpace(x.csl_shipment))
//                 .Select((x, index) => new { x.csl_shipment, index })
//                 .GroupBy(x => x.csl_shipment)
//                 .ToDictionary(g => g.Key, g => g.Min(x => x.index));

//             var shipments = repositoryService.ShpShipmentRepository.GetAllReadonly()
//                 .Where(x => shipmentPks.Contains(x.pk))
//                 .ToList()
//                 .OrderBy(x => shipmentPkOrder.ContainsKey(x.pk) ? shipmentPkOrder[x.pk] : int.MaxValue)
//                 .ToList();

//             var docDataMap = repositoryService.JobDocDataRepository.GetAllReadonly()
//                 .Where(x => x.parent_table == "SHP" && shipmentPks.Contains(x.related_key))
//                 .ToList()
//                 .GroupBy(x => x.related_key)
//                 .ToDictionary(
//                     g => g.Key,
//                     g => g.OrderByDescending(x => x.CreationTime)
//                         .ThenByDescending(x => x.Id)
//                         .First());

//             var jobMap = repositoryService.JobJobRepository.GetAllReadonly()
//                 .Where(x => x.job_parent_table_code == "SHP"
//                     && x.job_is_active == 1
//                     && shipmentPks.Contains(x.job_parent_id))
//                 .ToList()
//                 .GroupBy(x => x.job_parent_id)
//                 .ToDictionary(
//                     g => g.Key,
//                     g => g.OrderByDescending(x => x.CreationTime)
//                         .ThenByDescending(x => x.Id)
//                         .Select(x => x.job_job_num)
//                         .FirstOrDefault() ?? string.Empty);

//             var routingRows = BuildRoutingRows(repositoryService, consol.pk);
//             var containerRows = BuildContainerRows(repositoryService, consol.pk);
//             var shipmentRows = BuildShipmentRows(shipments, docDataMap, jobMap, consol);

//             var exportAgentAddr = ResolveOrgAddress(repositoryService, consol.con_sending_forwarder_address);
//             var importAgentAddr = ResolveOrgAddress(repositoryService, consol.con_receiving_forwarder_address);
//             var importAgentAddress = BuildImportAgentAddress(repositoryService, consol);
//             var containers = repositoryService.CtrContainerRepository.GetAllReadonly()
//     .Where(x => x.ctr_consol == consol.pk && x.ctr_is_active == 1)
//     .ToList();
//             var totals = BuildCoverNoteTotals(consol, containers, shipments);
//             var ports = BuildPorts(repositoryService, consol);
//             var logoBase64 = GetBranchLogoDataUri(repositoryService, session, contentRootPath);
//             var vessel = repositoryService.VesselListRepository.GetAllReadonly()
//                 .Where(x => x.vessel_name == consol.con_vessel)
//                 .Where(x => x.is_active == 1).FirstOrDefault();
//             string imoValue = string.Empty;
//             if (vessel != null)
//             {
//                 imoValue = vessel.vessel_name ?? string.Empty;
//             }
//             return new CoverNotePdfTemplateDto
//             {
//                 LogoBase64 = logoBase64,
//                 CompanyName = company?.name ?? branch?.branch_name ?? string.Empty,
//                 CompanyAddressMultiLine = BuildMultiLineAddress(
//                     branch?.address1,
//                     branch?.address2,
//                     branch?.address3,
//                     branch?.city,
//                     branch?.state,
//                     branch?.postal_code,
//                     branch?.country_code),
//                 CompanyAddress1 = branch.address1 ?? string.Empty,
//                 CompanyAddress2 = branch.address2 ?? string.Empty,
//                 CompanyPhone = !string.IsNullOrWhiteSpace(branch?.phone) ? $"Phone: {branch.phone}" : string.Empty,
//                 Carrier = consol.con_carrier ?? string.Empty,
//                 Title = "Cover Sheet",
//                 ConsolNo = consol.con_unique_consign_ref ?? string.Empty,
//                 ConReleaseType = consol.con_release_type ?? string.Empty,
//                 PrintDateText = Clock.Now.ToString("dd-MMM-yy HH:mm", CultureInfo.InvariantCulture),
//                 PrintedBy = !string.IsNullOrWhiteSpace(session.full_name) ? session.full_name : (session.login_name ?? string.Empty),
//                 ExportAgent = BuildExportAgentFromBranch(branch),
//                 ImportAgent = BuildPartyFromAddJobAddress(importAgentAddress),
//                 TotalOuterPackages = totals.TotalOuterPackages,
//                 TotalInnerPackages = totals.TotalInnerPackages,
//                 TotalWeight = totals.TotalWeight,
//                 TotalVolume = totals.TotalVolume,
//                 TotalChargeable = totals.TotalChargeable,
//                 VesselVoyageIMOText = SafeJoin(" / ", consol.con_vessel, consol.con_voyage, imoValue),
//                 VesselVoyageText = SafeJoin(" / ", consol.con_vessel, consol.con_voyage),
//                 OceanBillOfLading = consol.con_master_bill_num ?? string.Empty,
//                 MasterFreight = NormalizeFreightTerms(consol.con_prepaid_collect),
//                 CarrierBookingReference = consol.con_booking_reference ?? string.Empty,
//                 AgentsReference = consol.con_agents_reference ?? string.Empty,
//                 DepartureCtoText = BuildCtoText(shipments.Select(x => x.shp_export_depot_address).ToList(), "EXPORT RECEIVING DEPOT"),
//                 DepartureCtoPhone = string.Empty,
//                 DepartureCtoFax = string.Empty,
//                 ArrivalCtoText = BuildCtoText(shipments.Select(x => x.shp_import_depot_address).ToList(), "GOODS AVAILABLE AT"),
//                 ArrivalCtoPhone = string.Empty,
//                 ArrivalCtoFax = string.Empty,
//                 FirstForeignPort = ports.FirstForeignPort,
//                 FirstArrivalPort = ports.FirstArrivalPort,
//                 LastForeignPort = ports.LastForeignPort,
//                 RoutingRows = routingRows,
//                 ContainerRows = containerRows,
//                 ShipmentRows = shipmentRows
//             };
//         }

//         private static CoverNotePartyDto BuildParty(ORG_ADDRESS orgAddress)
//         {
//             if (orgAddress == null)
//             {
//                 return new CoverNotePartyDto();
//             }

//             return new CoverNotePartyDto
//             {
//                 Name = orgAddress.company_name ?? string.Empty,
//                 AddressMultiLine = BuildMultiLineAddress(
//                     orgAddress.address1,
//                     orgAddress.address2,
//                     orgAddress.address3,
//                     orgAddress.city,
//                     orgAddress.state,
//                     orgAddress.postal_code,
//                     orgAddress.country_code),
//                 Phone = orgAddress.phone ?? string.Empty,
//                 Fax = orgAddress.fax ?? string.Empty
//             };
//         }

//         private static ORG_ADDRESS ResolveOrgAddress(IRepositoryService repositoryService, string pk)
//         {
//             if (string.IsNullOrWhiteSpace(pk))
//             {
//                 return null;
//             }

//             return repositoryService.OrgAddressRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == pk);
//         }
//         private static CoverNotePartyDto BuildExportAgentFromBranch(SYS_BRANCH branch)
//         {
//             if (branch == null)
//             {
//                 return new CoverNotePartyDto();
//             }

//             return new CoverNotePartyDto
//             {
//                 Name = branch.branch_name ?? branch.code ?? string.Empty,
//                 AddressMultiLine = BuildMultiLineAddress(
//                     branch.address1,
//                     branch.address2,
//                     branch.address3,
//                     branch.city,
//                     branch.state,
//                     branch.postal_code,
//                     branch.country_code),
//                 Phone = branch.phone ?? string.Empty,
//                 Fax = branch.fax ?? string.Empty
//             };
//         }

//         private static ADD_JOB_ADDRESS BuildImportAgentAddress(
//     IRepositoryService repositoryService,
//     CON_CONSOL consol)
//         {
//             if (consol == null)
//             {
//                 return null;
//             }

//             return repositoryService.AddJobAddressRepository.GetAllReadonly()
//                 .FirstOrDefault(x =>
//                     x.add_parent_id == consol.pk &&
//                     x.add_parent_table_code == "CON" &&
//                     x.add_is_active == 1 &&
//                     x.add_address_type == "OVERSEAS_AGENT");
//         }
//         private static CoverNotePartyDto BuildPartyFromAddJobAddress(ADD_JOB_ADDRESS address)
//         {
//             if (address == null)
//             {
//                 return new CoverNotePartyDto();
//             }

//             return new CoverNotePartyDto
//             {
//                 Name = address.add_address_name ?? string.Empty,
//                 AddressMultiLine = BuildMultiLineAddress(
//                     address.add_address1,
//                     address.add_address2,
//                     address.add_address3,
//                     address.add_city,
//                     address.add_state,
//                     address.add_postal_code,
//                     address.add_country_code),
//                 Phone = address.add_phone ?? string.Empty,
//                 Fax = address.add_fax ?? string.Empty
//             };
//         }
//         private static List<CoverNoteRoutingRowDto> BuildRoutingRows(IRepositoryService repositoryService, string consolPk)
//         {
//             return repositoryService.RoutingRepository.GetAllReadonly()
//                 .Where(x => x.routing_is_active == 1
//                     && x.routing_parent_type == "CON"
//                     && x.routing_parent_pk == consolPk)
//                 .OrderBy(x => x.routing_leg_order)
//                 .ThenBy(x => x.Id)
//                 .Select(x => new CoverNoteRoutingRowDto
//                 {
//                     Mode = x.routing_transport_mode ?? string.Empty,
//                     VesselVoyage = SafeJoin(" / ", x.routing_vessel, x.routing_voyage_flight),
//                     Carrier = x.routing_carrier ?? string.Empty,
//                     LoadPort = x.routing_load_port ?? string.Empty,
//                     DischargePort = x.routing_discharge_port ?? string.Empty,
//                     Etd = FormatDateText(x.routing_etd),
//                     Eta = FormatDateText(x.routing_eta)
//                 })
//                 .ToList();
//         }

//         private static (string TotalOuterPackages, string TotalInnerPackages, string TotalWeight, string TotalVolume, string TotalChargeable)
// BuildCoverNoteTotals(
//     CON_CONSOL consol,
//     List<CTR_CONTAINER> containers,
//     List<SHP_SHIPMENT> shipments)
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
//         private static List<CoverNoteContainerRowDto> BuildContainerRows(IRepositoryService repositoryService, string consolPk)
//         {
//             var rows = new List<CoverNoteContainerRowDto>();
//             var packings = new List<PAC_JOB_PACKING>();
//             var containers = repositoryService.CtrContainerRepository.GetAllReadonly()
//                             .Where(x => x.ctr_consol == consolPk && x.ctr_is_active == 1)
//                             .ToList();

//             if (containers == null || !containers.Any())
//                 return rows;

//             var containerNumbers = containers.Where(x => !string.IsNullOrWhiteSpace(x.ctr_container_num))
//                                    .Select(x => x.ctr_container_num.Trim())
//                                    .Distinct()
//                                    .ToList();
//             packings = repositoryService.PacJobPackingRepository.GetAllReadonly()
//                           .Where(x => x.pac_is_active == 1 && !string.IsNullOrWhiteSpace(x.pac_container_num) && containerNumbers.Contains(x.pac_container_num))
//                           .ToList();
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

//                 rows.Add(new CoverNoteContainerRowDto
//                 {
//                     ContainerNo = ctr.ctr_container_num ?? string.Empty,
//                     Type = FirstNotEmpty(
//                         ctr.ctr_type,
//                         firstPacking?.pac_container_type),
//                     Mode = ctr.ctr_delivery_mode ?? string.Empty,
//                     SealNo = ctr.ctr_seal_num ?? string.Empty,
//                     // 相同 container no 的 packing gross weight 加总
//                     WeightText = matchedPackings.Any()
//                         ? FormatMeasure(totalGrossWeight, firstPacking?.pac_weight_unit)
//                         : string.Empty,
//                     // 相同 container no 的 packing volume 加总
//                     VolumeText = matchedPackings.Any()
//                         ? FormatMeasure(totalVolume, firstPacking?.pac_actual_volume_uom)
//                         : string.Empty,

//                     // 相同 container no 的 package count 加总
//                     PacksText = matchedPackings.Any()
//                         ? FormatInt(
//                             totalPackages,
//                             FirstNotEmpty(firstPacking?.pac_pack_type_desc, firstPacking?.pac_pack_type))
//                         : string.Empty
//                 });

//             }
//             return rows;
//         }

//         private static List<CoverNoteShipmentRowDto> BuildShipmentRows(
//             List<SHP_SHIPMENT> shipments,
//             Dictionary<string, JOB_DOC_DATA> docDataMap,
//             Dictionary<string, string> jobMap,
//             CON_CONSOL consol)
//         {
//             var rows = new List<CoverNoteShipmentRowDto>();

//             foreach (var shipment in shipments.OrderBy(x => x.CreationTime).ThenBy(x => x.Id))
//             {
//                 docDataMap.TryGetValue(shipment.pk, out var docData);
//                 jobMap.TryGetValue(shipment.pk, out var jobNo);

//                 rows.Add(new CoverNoteShipmentRowDto
//                 {
//                     Hbl = PickFirstNonEmpty(docData?.housebill_number, shipment.shp_house_bill),
//                     JobRef = jobNo ?? string.Empty,
//                     Master = PickFirstNonEmpty(docData?.masterbill_number, consol.con_master_bill_num),
//                     Origin = PickFirstNonEmpty(shipment.shp_origin, docData?.origin_code),
//                     ServiceLevel = PickFirstNonEmpty(shipment.shp_service_level, docData?.service_level),
//                     ConsignorText = BuildPartyInlineText(
//                         docData?.shipper_code,
//                         PickFirstNonEmpty(docData?.origin_code, shipment.shp_origin),
//                         PickFirstNonEmpty(docData?.shipper_name, docData?.shipper_name_desc)),
//                     ConsignorShipperCode = docData?.shipper_code,
//                     ConsignorOriginCode = docData?.origin_code ?? shipment.shp_origin,
//                     ConsignorShipperDesc = docData?.shipper_name ?? docData?.shipper_name_desc,
//                     DeclaredValueText = FormatDeclaredValue(shipment.shp_goods_value, shipment.shp_goods_value_currency),
//                     Charges = NormalizeFreightTerms(PickFirstNonEmpty(shipment.shp_freight_terms, consol.con_prepaid_collect, docData?.freight_terms)),
//                     Permit = consol.con_customs_reference ?? string.Empty,
//                     //DestinationFee = PickFirstNonEmpty(shipment.shp_destination, docData?.destination_code),
//                     DestinationFee = shipment.shp_dagent_fee ?? string.Empty,
//                     //ReleaseType = NormalizeReleaseType(PickFirstNonEmpty(shipment.shp_release_type, consol.con_release_type)),
//                     ReleaseType = shipment.shp_release_type ?? consol.con_release_type,
//                     ConsigneeText = BuildPartyInlineText(
//                         docData?.consignee_code,
//                         PickFirstNonEmpty(docData?.destination_code, shipment.shp_destination),
//                         PickFirstNonEmpty(docData?.consignee_name, docData?.consignee_name_desc)),
//                     ConsigneeCode = docData?.consignee_code ?? string.Empty,
//                     ConsigneeDestination = docData?.destination_code ?? shipment?.shp_destination,
//                     ConsigneeDesc = docData?.consignee_name ?? docData?.consignee_name_desc,
//                     WeightText = FormatNumberWithUnit(shipment.shp_actual_weight, shipment.shp_unit_of_weight),
//                     VolumeText = FormatNumberWithUnit(shipment.shp_actual_volume, shipment.shp_unit_of_volume),
//                     PacksText = FormatPacks(shipment.shp_outer_packs ?? shipment.shp_total_package_count, shipment.shp_pack_type),
//                     GoodsDescription = PickFirstNonEmpty(docData?.goods_description, shipment.shp_goods_description)
//                 });
//             }

//             return rows;
//         }

//         private static (string TotalOuterPackages, string TotalInnerPackages, string TotalWeight, string TotalVolume, string TotalChargeable)
//             BuildTotals(CON_CONSOL consol, List<SHP_SHIPMENT> shipments)
//         {
//             var outerTotal = consol.con_total_packs ?? shipments.Sum(x => x.shp_outer_packs ?? 0);
//             var allPacksTotal = shipments.Sum(x => x.shp_total_package_count ?? 0);
//             var innerTotal = Math.Max(0, allPacksTotal - outerTotal);

//             var weight = consol.con_total_gw ?? shipments.Sum(x => x.shp_actual_weight ?? 0m);
//             var volume = consol.con_total_cbm ?? shipments.Sum(x => x.shp_actual_volume ?? 0m);
//             var chargeable = consol.con_total_cw
//                 ?? consol.con_consol_chargeable
//                 ?? shipments.Sum(x => x.shp_actual_chargeable ?? 0m);

//             return (
//                 outerTotal.ToString(CultureInfo.InvariantCulture),
//                 innerTotal.ToString(CultureInfo.InvariantCulture),
//                 FormatNumberWithUnit(weight, string.Empty),
//                 FormatNumberWithUnit(volume, string.Empty),
//                 FormatNumberWithUnit(chargeable, string.Empty)
//             );
//         }

//         private static (string FirstForeignPort, string FirstArrivalPort, string LastForeignPort)
//             BuildPorts(IRepositoryService repositoryService, CON_CONSOL consol)
//         {
//             return (
//                 BuildPortDisplay(repositoryService, consol.con_first_foreign_port),
//                 BuildPortDisplay(repositoryService, consol.con_port_of_first_arrival),
//                 BuildPortDisplay(repositoryService, consol.con_last_foreign_port)
//             );
//         }

//         private static string BuildPortDisplay(IRepositoryService repositoryService, string portCode)
//         {
//             if (string.IsNullOrWhiteSpace(portCode))
//             {
//                 return string.Empty;
//             }

//             var port = repositoryService.RlPortCodeRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.rl_code == portCode);
//             if (port == null || string.IsNullOrWhiteSpace(port.rl_port_name))
//             {
//                 return portCode;
//             }

//             return $"{portCode} - {port.rl_port_name}";
//         }

//         private static string BuildCtoText(List<string> values, string fallbackTitle)
//         {
//             var normalized = values
//                 .Where(x => !string.IsNullOrWhiteSpace(x))
//                 .Select(x => x.Trim())
//                 .Distinct()
//                 .ToList();

//             if (!normalized.Any())
//             {
//                 return fallbackTitle;
//             }

//             return string.Join("\n", normalized);
//         }

//         private static string BuildPartyInlineText(string code, string portCode, string name)
//         {
//             var firstLine = SafeJoin("   ", code, portCode);
//             if (string.IsNullOrWhiteSpace(firstLine))
//             {
//                 return name ?? string.Empty;
//             }

//             if (string.IsNullOrWhiteSpace(name))
//             {
//                 return firstLine;
//             }

//             return $"{firstLine}\n{name}";
//         }

//         private static string BuildMultiLineAddress(
//             string addr1,
//             string addr2,
//             string addr3,
//             string city,
//             string state,
//             string postalCode,
//             string countryCode)
//         {
//             var lines = new List<string>();
//             if (!string.IsNullOrWhiteSpace(addr1)) lines.Add(addr1.Trim());
//             if (!string.IsNullOrWhiteSpace(addr2)) lines.Add(addr2.Trim());
//             if (!string.IsNullOrWhiteSpace(addr3)) lines.Add(addr3.Trim());

//             var cityLineParts = new[] { city, state, postalCode, countryCode }
//                 .Where(x => !string.IsNullOrWhiteSpace(x))
//                 .Select(x => x.Trim())
//                 .ToList();
//             if (cityLineParts.Any())
//             {
//                 lines.Add(string.Join(", ", cityLineParts));
//             }

//             return string.Join("\n", lines);
//         }

//         private static string FormatDateText(string text)
//         {
//             if (string.IsNullOrWhiteSpace(text))
//             {
//                 return string.Empty;
//             }

//             if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)
//                 || DateTime.TryParse(text, out dt))
//             {
//                 return dt.ToString("dd-MMM-yy", CultureInfo.InvariantCulture);
//             }

//             return text;
//         }

//         private static string FormatNumberWithUnit(decimal? number, string unit)
//         {
//             if (!number.HasValue)
//             {
//                 return string.Empty;
//             }

//             var numText = number.Value.ToString("0.###", CultureInfo.InvariantCulture);
//             if (string.IsNullOrWhiteSpace(unit))
//             {
//                 return numText;
//             }

//             return $"{numText} {unit.Trim()}";
//         }

//         private static string FormatPacks(int? value, string unit)
//         {
//             if (!value.HasValue)
//             {
//                 return string.Empty;
//             }

//             if (string.IsNullOrWhiteSpace(unit))
//             {
//                 return value.Value.ToString(CultureInfo.InvariantCulture);
//             }

//             return $"{value.Value.ToString(CultureInfo.InvariantCulture)} {unit.Trim()}";
//         }

//         private static string FormatDeclaredValue(decimal? value, string currency)
//         {
//             if (!value.HasValue)
//             {
//                 return string.Empty;
//             }

//             if (string.IsNullOrWhiteSpace(currency))
//             {
//                 return value.Value.ToString("0.##", CultureInfo.InvariantCulture);
//             }

//             return $"{currency.Trim()} {value.Value.ToString("0.##", CultureInfo.InvariantCulture)}";
//         }

//         private static string NormalizeFreightTerms(string value)
//         {
//             if (string.IsNullOrWhiteSpace(value))
//             {
//                 return string.Empty;
//             }

//             var normalized = value.Trim().ToUpperInvariant();
//             if (normalized == "PP" || normalized == "PREPAID")
//             {
//                 return "Prepaid";
//             }

//             if (normalized == "CC" || normalized == "COLLECT")
//             {
//                 return "Collect";
//             }

//             return value;
//         }

//         private static string NormalizeReleaseType(string value)
//         {
//             if (string.IsNullOrWhiteSpace(value))
//             {
//                 return string.Empty;
//             }

//             return string.Equals(value.Trim(), "TLX", StringComparison.OrdinalIgnoreCase)
//                 ? "Telex Release"
//                 : value;
//         }

//         private static string PickFirstNonEmpty(params string[] values)
//         {
//             return values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? string.Empty;
//         }

//         private static string SafeJoin(string sep, params string[] values)
//         {
//             return string.Join(sep, values.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
//         }


//         private static string GetBranchLogoDataUri(
//       IRepositoryService repositoryService,
//       UserSessionInfoDto session,
//       string contentRootPath)
//         {
//             //session.branch_code = "WCG";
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
//                 logoFileName = "PDF_CON_000003.png";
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
//                     "PDF_CON_000003.png");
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
//     }
// }