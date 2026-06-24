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
// using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

// namespace SjcEBooking.Application.Pdf.Shipment
// {
//     internal static class ArrivalNoticePdfTemplateFactory
//     {
//         public static ArrivalNoticePdfTemplateDto Build(
//             IRepositoryService repositoryService,
//             SHP_SHIPMENT shipment,
//             UserSessionInfoDto session, string contentRootPath,
//             IReadOnlyList<CTR_CONTAINER> preloadedContainers = null)
//         {

//             //session.user_id = 1;
//             //session.branch_pk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";
//             //session.company_pk = "03325E9C-785C-49EE-9459-4F6A10C5FED6";
//             //session.full_name = "test";

//             var dto = new ArrivalNoticePdfTemplateDto();

//             // --- Pure mapping: shipment fields (no Repository needed) ---
//             dto.ShipmentNo = shipment.shp_consign_no ?? string.Empty;
//             dto.HouseBillOfLading = shipment.shp_house_bill ?? string.Empty;
//             dto.OrderNumbers = shipment.shp_po_number ?? string.Empty;
//             dto.ReleaseType = shipment.shp_release_type ?? string.Empty;
//             dto.CommodityType = shipment.shp_commodity ?? string.Empty;
//             dto.GoodsDescription = shipment.shp_goods_description ?? string.Empty;
//             dto.MarksAndNumbers = shipment.shp_marks_nos ?? string.Empty;
//             dto.Eta = shipment.shp_eta ?? string.Empty;
//             dto.Etd = shipment.shp_etd ?? string.Empty;
//             dto.EtaDelivery = shipment.shp_eta ?? string.Empty;
//             dto.EstDelivery = shipment.shp_est_delivery ?? string.Empty;
//             dto.Destination = FormatPortDisplay(shipment.shp_destination, shipment.shp_destination_name);
//             dto.GoodsCollectedFrom = FormatPortDisplay(shipment.shp_origin, shipment.shp_origin_name);
//             dto.GoodsDeliveredTo = FormatPortDisplay(shipment.shp_place_of_delivery, shipment.shp_place_of_delivery_name);
//             dto.Packages = FormatPackages(shipment);
//             dto.PackageWeight = FormatDecimal(shipment.shp_actual_weight, shipment.shp_unit_of_weight);
//             dto.PackageVolume = FormatDecimal(shipment.shp_actual_volume, shipment.shp_unit_of_volume);
//             dto.Chargeable = FormatDecimal(shipment.shp_actual_chargeable, shipment.shp_unit_of_volume);
//             dto.ConsigneeHeader = "THE IMPORT MANAGER";

//             // --- Session fields ---
//             dto.PrintedDate = DateTime.Now.ToString("dd-MMM-yy HH:mm", CultureInfo.InvariantCulture);
//             dto.PrintedBy = session?.full_name ?? string.Empty;

//             // --- Defaults for DB-dependent fields (safe when repository is null) ---
//             dto.ConsolNo = string.Empty;
//             dto.OceanBillOfLading = string.Empty;
//             dto.VesselVoyage = string.Empty;
//             dto.AvailableDate = string.Empty;
//             dto.ContainerRows = new List<ArrivalNoticeContainerRow>();
//             dto.ConsignorDesc = string.Empty;
//             dto.ConsigneeDesc = string.Empty;
//             dto.ConsigneeCompanyName = string.Empty;
//             dto.ConsigneeAddress = string.Empty;
//             dto.CompanyName = string.Empty;
//             dto.CompanyAddress = string.Empty;
//             dto.CompanyTel = string.Empty;
//             dto.LogoDataUri = GetBranchLogoDataUri(repositoryService, session, contentRootPath) ?? string.Empty;

//             var branch = repositoryService.SysBranchRepository.GetAllReadonly()
//               .FirstOrDefault(x => x.pk == session.branch_pk);

//             // --- Container information (can use pre-loaded data without a repository) ---
//             var containers = preloadedContainers != null
//                 ? preloadedContainers
//                     .Where(x => x.ctr_shipment == shipment.pk && x.ctr_is_active == 1)
//                     .ToList()
//                 : new List<CTR_CONTAINER>();

//             var pack = repositoryService.PacJobPackingRepository.GetAllReadonly()
//                .Where(x => x.pac_shp == shipment.pk).ToList();

//             var containerRows = new List<ArrivalNoticeContainerRow>();
//             if (repositoryService == null)
//             {
//                 if (pack != null && pack.Any())
//                 {
//                     foreach (var item in pack)
//                     {
//                         containerRows.Add(new ArrivalNoticeContainerRow
//                         {
//                             ContainerNo = item.pac_container_num ?? string.Empty,
//                             SealNo = item.pac_seal_num ?? string.Empty,
//                             ContainerType = item.pac_container_type,
//                             Weight = FormatMeasure(item.pac_gross_weight, item.pac_weight_unit),
//                             Volume = FormatMeasure(item.pac_actual_volume, item.pac_actual_volume_uom),
//                             Packs = FormatInt(item.pac_package_count, item.pac_pack_type)
//                         });
//                     }
//                 }
//                 dto.ContainerRows = containerRows;
//                 dto.AvailableDate = containers.FirstOrDefault()?.ctr_fcl_available ?? string.Empty;
//                 return dto;
//             }

//             //if (repositoryService == null)
//             //{
//             //    dto.ContainerRows = containers.Select(c => new ArrivalNoticeContainerRow
//             //    {
//             //        ContainerNo = c.ctr_container_num ?? string.Empty,
//             //        SealNo = c.ctr_seal_num ?? string.Empty,
//             //        ContainerType = c.ctr_type ?? string.Empty,
//             //        Weight = FormatDecimal(c.ctr_gross_weight, c.ctr_gross_weight_uom),
//             //        Volume = FormatDecimal(c.ctr_volume, c.ctr_volume_uom),
//             //        Packs = FormatInt(c.ctr_pack_count, c.ctr_pack_type)
//             //    }).ToList();
//             //    dto.AvailableDate = containers.FirstOrDefault()?.ctr_fcl_available ?? string.Empty;
//             //    return dto;
//             //}

//             // --- Consol information ---
//             var csl = repositoryService.CslConShipRepository.GetAllReadonly()
//                 .Where(x => x.csl_shipment == shipment.pk)
//                 .FirstOrDefault();
//             CON_CONSOL consol = null;
//             if (csl != null)
//             {
//                 consol = repositoryService.ConConsolRepository.GetAllReadonly()
//                     .Where(x => x.pk == csl.csl_consol)
//                     .FirstOrDefault();
//             }
//             if (consol != null)
//             {
//                 dto.ConsolNo = consol.con_unique_consign_ref ?? string.Empty;
//                 dto.OceanBillOfLading = consol.con_master_bill_num ?? string.Empty;
//                 var vessel = consol.con_vessel ?? string.Empty;
//                 var voyage = consol.con_voyage ?? string.Empty;
//                 dto.VesselVoyage = (string.IsNullOrWhiteSpace(vessel) && string.IsNullOrWhiteSpace(voyage))
//                     ? string.Empty
//                     : $"{vessel}/{voyage}";
//             }

//             // --- Container information ---
//             containers = repositoryService.CtrContainerRepository.GetAllReadonly()
//                 .Where(x => x.ctr_shipment == shipment.pk && x.ctr_is_active == 1)
//                 .ToList();
//             //dto.ContainerRows = containers.Select(c => new ArrivalNoticeContainerRow
//             //{
//             //    ContainerNo = c.ctr_container_num ?? string.Empty,
//             //    SealNo = c.ctr_seal_num ?? string.Empty,
//             //    ContainerType = c.ctr_type ?? string.Empty,
//             //    Weight = FormatDecimal(c.ctr_gross_weight, c.ctr_gross_weight_uom),
//             //    Volume = FormatDecimal(c.ctr_volume, c.ctr_volume_uom),
//             //    Packs = FormatInt(c.ctr_pack_count, c.ctr_pack_type)
//             //}).ToList();
//             if (pack != null && pack.Any())
//             {
//                 foreach (var item in pack)
//                 {
//                     containerRows.Add(new ArrivalNoticeContainerRow
//                     {
//                         ContainerNo = item.pac_container_num ?? string.Empty,
//                         SealNo = item.pac_seal_num ?? string.Empty,
//                         ContainerType = item.pac_container_type,
//                         Weight = FormatMeasure(item.pac_gross_weight, item.pac_weight_unit),
//                         Volume = FormatMeasure(item.pac_actual_volume, item.pac_actual_volume_uom),
//                         Packs = FormatInt(item.pac_package_count, item.pac_pack_type)
//                     });
//                 }
//             }
//             dto.ContainerRows = containerRows;
//             dto.AvailableDate = containers.FirstOrDefault()?.ctr_fcl_available ?? string.Empty;

//             // --- Address information (SHIPPER / CONSIGNEE) ---
//             var addresses = repositoryService.AddJobAddressRepository.GetAllReadonly()
//                 .Where(x => x.add_parent_id == shipment.pk
//                          && x.add_parent_table_code == "SHP"
//                          && x.add_is_active == 1)
//                 .ToList();
//             var shipperAddr = addresses.FirstOrDefault(x => x.add_address_type == "SHIPPER");
//             var consigneeAddr = addresses.FirstOrDefault(x => x.add_address_type == "CONSIGNEE");
//             dto.ConsignorDesc = BuildAddressDesc(shipperAddr);
//             dto.ConsigneeDesc = BuildAddressDesc(consigneeAddr);
//             dto.ConsigneeCompanyName = consigneeAddr?.add_address_name ?? string.Empty;
//             dto.ConsigneeAddress = BuildConsigneeAddress(consigneeAddr);

//             // --- Company information ---
//             SYS_COMPANY company = new SYS_COMPANY();
//             if (session != null && !string.IsNullOrWhiteSpace(session.company_pk))
//             {
//                 company = repositoryService.SysCompanyRepository.GetAllReadonly()
//                    .FirstOrDefault(x => x.pk == session.company_pk);
//                 if (company != null)
//                 {
//                     dto.CompanyName = company.name ?? string.Empty;
//                     dto.CompanyTel = company.phone ?? string.Empty;
//                     var sb = new StringBuilder();
//                     if (!string.IsNullOrWhiteSpace(company.address1)) sb.AppendLine(company.address1);
//                     if (!string.IsNullOrWhiteSpace(company.address2)) sb.AppendLine(company.address2);
//                     if (!string.IsNullOrWhiteSpace(company.address3)) sb.AppendLine(company.address3);
//                     if (!string.IsNullOrWhiteSpace(company.city)) sb.Append(company.city);
//                     if (!string.IsNullOrWhiteSpace(company.country_code))
//                     {
//                         if (sb.Length > 0) sb.Append(", ");
//                         sb.Append(company.country_code);
//                     }
//                     dto.CompanyAddress = sb.ToString().TrimEnd();
//                 }
//             }

//             dto.CompanyAddress1 = branch?.address1 ?? company.address1;
//             dto.CompanyAddress2 = branch?.address2 ?? company.address2;

//             return dto;
//         }

//         private static string FormatDecimal(decimal? value, string uom)
//         {
//             if (!value.HasValue) return string.Empty;
//             return string.IsNullOrWhiteSpace(uom)
//                 ? value.Value.ToString("0.000", CultureInfo.InvariantCulture)
//                 : $"{value.Value.ToString("0.000", CultureInfo.InvariantCulture)} {uom}";
//         }

//         private static string FormatInt(int? value, string uom)
//         {
//             if (!value.HasValue) return string.Empty;
//             return string.IsNullOrWhiteSpace(uom)
//                 ? value.Value.ToString()
//                 : $"{value.Value} {uom}";
//         }

//         private static string FormatPortDisplay(string code, string name)
//         {
//             if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(name))
//                 return string.Empty;
//             if (string.IsNullOrWhiteSpace(code)) return name ?? string.Empty;
//             if (string.IsNullOrWhiteSpace(name)) return code;
//             return $"{code} = {name}";
//         }

//         private static string FormatPackages(SHP_SHIPMENT shipment)
//         {
//             var packType = shipment.shp_pack_type ?? string.Empty;
//             var outer = shipment.shp_outer_packs.HasValue
//                 ? $"{shipment.shp_outer_packs.Value} {packType} (Outer)".Trim()
//                 : string.Empty;
//             var inner = shipment.shp_total_package_count.HasValue
//                 ? $"{shipment.shp_total_package_count.Value} CTN (Inner)"
//                 : string.Empty;
//             if (string.IsNullOrWhiteSpace(outer) && string.IsNullOrWhiteSpace(inner))
//                 return string.Empty;
//             if (string.IsNullOrWhiteSpace(inner)) return outer;
//             if (string.IsNullOrWhiteSpace(outer)) return inner;
//             return $"{outer}, {inner}";
//         }

//         private static string BuildAddressDesc(ADD_JOB_ADDRESS addr)
//         {
//             if (addr == null) return string.Empty;
//             var sb = new StringBuilder();
//             if (!string.IsNullOrWhiteSpace(addr.add_address_name)) sb.AppendLine(addr.add_address_name);
//             if (!string.IsNullOrWhiteSpace(addr.add_address1)) sb.AppendLine(addr.add_address1);
//             if (!string.IsNullOrWhiteSpace(addr.add_address2)) sb.AppendLine(addr.add_address2);
//             if (!string.IsNullOrWhiteSpace(addr.add_address3)) sb.AppendLine(addr.add_address3);
//             if (!string.IsNullOrWhiteSpace(addr.add_city)) sb.AppendLine(addr.add_city);
//             if (!string.IsNullOrWhiteSpace(addr.add_country_code)) sb.Append(addr.add_country_code);
//             return sb.ToString().TrimEnd();
//         }

//         private static string BuildConsigneeAddress(ADD_JOB_ADDRESS addr)
//         {
//             if (addr == null) return string.Empty;
//             var sb = new StringBuilder();
//             if (!string.IsNullOrWhiteSpace(addr.add_address1)) sb.AppendLine(addr.add_address1);
//             if (!string.IsNullOrWhiteSpace(addr.add_city)) sb.AppendLine(addr.add_city);
//             if (!string.IsNullOrWhiteSpace(addr.add_country_code)) sb.Append(addr.add_country_code);
//             return sb.ToString().TrimEnd();
//         }


//         private static string GetBranchLogoDataUri(
//    IRepositoryService repositoryService,
//    UserSessionInfoDto session,
//    string contentRootPath)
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
//                 logoFileName = "PDF_SHP_000002.png";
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


//         private static string FormatMeasure(decimal? value, string uom)
//         {
//             if (!value.HasValue)
//             {
//                 return string.Empty;
//             }

//             var text = value.Value.ToString("0.###", CultureInfo.InvariantCulture);
//             return string.IsNullOrWhiteSpace(uom) ? text : $"{text} {uom}";
//         }
//     }
// }
