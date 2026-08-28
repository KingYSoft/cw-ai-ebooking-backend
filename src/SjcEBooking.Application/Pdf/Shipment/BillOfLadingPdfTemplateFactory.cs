// using Abp.Extensions;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Pdf.Dto;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Pdf.Shipment
// {
//     internal static class BillOfLadingPdfTemplateFactory
//     {
//         private const int FirstPageLineCapacity = 18;
//         private const int ContinuationPageLineCapacity = 28;
//         private const int MarksCharsPerLine = 28;
//         private const int DescriptionCharsPerLine = 54;

//         public static BillOfLadingPdfTemplateDto BuildBillOfLading(
//             IRepositoryService repositoryService,
//             SHP_SHIPMENT shipment,
//             UserSessionInfoDto session,
//             string versionNo)
//         {
//             var pac_list = repositoryService.PacJobPackingRepository.GetAllReadonly()
//                 .Where(x => x.pac_shp == shipment.pk && x.pac_is_active == 1)
//                 .ToList();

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
//             var docData = repositoryService.JobDocDataRepository.GetAllReadonly()
//                 .Where(x => x.parent_table == "SHP" && x.related_key == shipment.pk)
//                 .OrderByDescending(x => x.CreationTime)
//                 .ThenByDescending(x => x.Id)
//                 .FirstOrDefault();
//             if (docData == null)
//             {
//                 throw new AppException("doc data is null, cannot print bill of lading.");
//             }
//             var dd = pac_list.Select(a => a.pac_pack_type).Distinct().ToList();
//             var packUnits = new List<PACKAGE_TYPE>();
//             if (dd.Any())
//             {
//                 packUnits = repositoryService.PackageTypeRepository.GetAllReadonly()
//                               .Where(a => dd.Contains(a.code) && a.is_active == 1)
//                               .ToList();
//             }

//             var bill = new BillOfLadingPdfTemplateDto()
//             {
//                 BillNo = docData.housebill_number,
//                 ConsigneeDesc = docData.consignee_address_desc,
//                 ShipperDesc = docData.shipper_address_desc,
//                 DeliveryAgentDesc = docData.delivery_agent_address_desc,
//                 NotifyPartyDesc = docData.np1_address_desc + (string.IsNullOrWhiteSpace(docData.np2_address_desc) ? "" : "\n" + docData.np2_address_desc),
//                 VesselVoyage = $"{docData.vessel_name} / {docData.voyage_number}",
//                 PlaceOfReceipt = docData.place_of_receipt_name,
//                 PortOfLoading = docData.port_of_loading_name,
//                 PortOfDischarge = docData.port_of_discharge_name,
//                 PlaceOfDelivery = docData.place_of_delivery_name,
//                 FreightPayableAt = docData.pay_at,
//                 NoOfOriginalsDesc = FormatNoOfOriginals(docData.number_of_original),
//                 PlaceOfIssue = docData.place_of_issue_name,
//                 PlaceOfIssueDate = FormatDateTime(docData.issue_date),
//                 ConsolRefNo = consol?.con_unique_consign_ref,
//                 ShippedOnBoardDate = FormatDateTime(docData.on_board_date),
//                 Eta = docData.eta,
//                 Etd = docData.etd,
//                 LogoDataUri = BuildLogoDataUri(),
//                 SayTotal = docData.say_total,
//                 FreightTerms = docData.freight_terms == "CC" ? "FREIGHT COLLECT" : (docData.freight_terms == "PP" ? "FREIGHT PREPAID" : ""),
//                 TelexRelease = shipment.shp_release_type == "TLX" ? "Telex Release" : "",
//                 PortOfOrigin = shipment.shp_origin_name,
//                 PortOfDestination = shipment.shp_destination_name,
//                 Gw = FormatDecimal(shipment.shp_actual_weight, shipment.shp_unit_of_weight),
//                 Cbm = FormatDecimal(shipment.shp_actual_volume, shipment.shp_unit_of_volume),
//                 PackageCount = FormatInt(shipment.shp_total_package_count, shipment.shp_pack_type),


//                 AsAgentDetail = docData.as_agent_detail,
//                 AsAgentOption = docData.as_agent_option
//             };

//             bill.ContainerRows = BuildContainerRows(pac_list, shipment, packUnits);
//             bill.MarksAndNumbersRows = PaginateTwoFields(docData);

//             // upper
//             bill.BillNo = string.IsNullOrWhiteSpace(bill.BillNo) ? string.Empty : bill.BillNo.ToUpperInvariant();
//             bill.ConsigneeDesc = string.IsNullOrWhiteSpace(bill.ConsigneeDesc) ? string.Empty : bill.ConsigneeDesc.ToUpperInvariant();
//             bill.ShipperDesc = string.IsNullOrWhiteSpace(bill.ShipperDesc) ? string.Empty : bill.ShipperDesc.ToUpperInvariant();
//             bill.DeliveryAgentDesc = string.IsNullOrWhiteSpace(bill.DeliveryAgentDesc) ? string.Empty : bill.DeliveryAgentDesc.ToUpperInvariant();
//             bill.NotifyPartyDesc = string.IsNullOrWhiteSpace(bill.NotifyPartyDesc) ? string.Empty : bill.NotifyPartyDesc.ToUpperInvariant();
//             bill.VesselVoyage = string.IsNullOrWhiteSpace(bill.VesselVoyage) ? string.Empty : bill.VesselVoyage.ToUpperInvariant();
//             bill.PlaceOfReceipt = string.IsNullOrWhiteSpace(bill.PlaceOfReceipt) ? string.Empty : bill.PlaceOfReceipt.ToUpperInvariant();
//             bill.PortOfLoading = string.IsNullOrWhiteSpace(bill.PortOfLoading) ? string.Empty : bill.PortOfLoading.ToUpperInvariant();
//             bill.PortOfDischarge = string.IsNullOrWhiteSpace(bill.PortOfDischarge) ? string.Empty : bill.PortOfDischarge.ToUpperInvariant();
//             bill.PlaceOfDelivery = string.IsNullOrWhiteSpace(bill.PlaceOfDelivery) ? string.Empty : bill.PlaceOfDelivery.ToUpperInvariant();
//             bill.FreightPayableAt = string.IsNullOrWhiteSpace(bill.FreightPayableAt) ? string.Empty : bill.FreightPayableAt.ToUpperInvariant();
//             bill.NoOfOriginalsDesc = string.IsNullOrWhiteSpace(bill.NoOfOriginalsDesc) ? string.Empty : bill.NoOfOriginalsDesc.ToUpperInvariant();
//             bill.PlaceOfIssue = string.IsNullOrWhiteSpace(bill.PlaceOfIssue) ? string.Empty : bill.PlaceOfIssue.ToUpperInvariant();
//             bill.ConsolRefNo = string.IsNullOrWhiteSpace(bill.ConsolRefNo) ? string.Empty : bill.ConsolRefNo.ToUpperInvariant();
//             bill.Eta = string.IsNullOrWhiteSpace(bill.Eta) ? string.Empty : bill.Eta.ToUpperInvariant();
//             bill.Etd = string.IsNullOrWhiteSpace(bill.Etd) ? string.Empty : bill.Etd.ToUpperInvariant();
//             bill.SayTotal = string.IsNullOrWhiteSpace(bill.SayTotal) ? string.Empty : bill.SayTotal.ToUpperInvariant();
//             bill.FreightTerms = string.IsNullOrWhiteSpace(bill.FreightTerms) ? string.Empty : bill.FreightTerms.ToUpperInvariant();
//             bill.PortOfOrigin = string.IsNullOrWhiteSpace(bill.PortOfOrigin) ? string.Empty : bill.PortOfOrigin.ToUpperInvariant();
//             bill.PortOfDestination = string.IsNullOrWhiteSpace(bill.PortOfDestination) ? string.Empty : bill.PortOfDestination.ToUpperInvariant();
//             bill.Gw = string.IsNullOrWhiteSpace(bill.Gw) ? string.Empty : bill.Gw.ToUpperInvariant();
//             bill.Cbm = string.IsNullOrWhiteSpace(bill.Cbm) ? string.Empty : bill.Cbm.ToUpperInvariant();
//             bill.PackageCount = string.IsNullOrWhiteSpace(bill.PackageCount) ? string.Empty : bill.PackageCount.ToUpperInvariant();
//             bill.AsAgentOption = string.IsNullOrWhiteSpace(bill.AsAgentOption) ? string.Empty : bill.AsAgentOption.ToUpperInvariant();
//             bill.AsAgentDetail = string.IsNullOrWhiteSpace(bill.AsAgentDetail) ? string.Empty : bill.AsAgentDetail.ToUpperInvariant();

//             bill.PageCount = 2 * (docData.number_of_original ?? 1);
//             return bill;
//         }

//         internal static List<BillOfLadingPdfContainerRow> BuildContainerRows(
//             IReadOnlyList<PAC_JOB_PACKING> pac_list,
//             SHP_SHIPMENT shipment,
//             List<PACKAGE_TYPE> packUnits)
//         {
//             var rows = new List<BillOfLadingPdfContainerRow>();
//             var count = pac_list?.Count ?? 0;
//             for (var i = 0; i < count; i++)
//             {
//                 var pac = pac_list[i];
//                 var rw = new BillOfLadingPdfContainerRow
//                 {
//                     ContainerNumber = pac.pac_container_num,
//                     SealNumber = pac.pac_seal_num,
//                     Type = pac.pac_container_type,
//                     Mode = shipment.shp_delivery_mode,
//                     Volume = FormatDecimal(pac.pac_actual_volume, pac.pac_actual_volume_uom),
//                     Weight = FormatDecimal(pac.pac_gross_weight, pac.pac_weight_unit)
//                 };
//                 var ppp = packUnits.FirstOrDefault(a => a.code == pac.pac_pack_type)?.desc;
//                 if (!string.IsNullOrWhiteSpace(ppp))
//                 {
//                     ppp = $"{ppp.ToUpperInvariant()}(s)";
//                 }
//                 rw.Packages = FormatInt(pac.pac_package_count, ppp);

//                 // upper
//                 rw.ContainerNumber = string.IsNullOrWhiteSpace(rw.ContainerNumber) ? string.Empty : rw.ContainerNumber.ToUpperInvariant();
//                 rw.SealNumber = string.IsNullOrWhiteSpace(rw.SealNumber) ? string.Empty : rw.SealNumber.ToUpperInvariant();
//                 rw.Type = string.IsNullOrWhiteSpace(rw.Type) ? string.Empty : rw.Type.ToUpperInvariant();
//                 rw.Mode = string.IsNullOrWhiteSpace(rw.Mode) ? string.Empty : rw.Mode.ToUpperInvariant();
//                 rw.Volume = string.IsNullOrWhiteSpace(rw.Volume) ? string.Empty : rw.Volume.ToUpperInvariant();
//                 rw.Weight = string.IsNullOrWhiteSpace(rw.Weight) ? string.Empty : rw.Weight.ToUpperInvariant();

//                 rows.Add(rw);
//             }
//             return rows;
//         }

//         public static List<BillOfLadingPdfMarksAndNumbersRow> PaginateTwoFields(JOB_DOC_DATA docData)
//         {
//             List<BillOfLadingPdfMarksAndNumbersRow> pageList = new List<BillOfLadingPdfMarksAndNumbersRow>();

//             // 空值处理
//             var field1 = docData.marks_nos ?? string.Empty;
//             var field2 = docData.goods_description ?? string.Empty;

//             // 按 \n 分割（完全保留原始行，包括空行）
//             var lines1 = field1.Split(new[] { "\n" }, StringSplitOptions.None);
//             var lines2 = field2.Split(new[] { "\n" }, StringSplitOptions.None);

//             // 取最长的行数，保证同步
//             int maxLine = Math.Max(lines1.Length, lines2.Length);

//             var currentPage1 = new StringBuilder();
//             var currentPage2 = new StringBuilder();

//             // 已累计行数（用于判断是否分页）
//             int lineCounter = 0;
//             // 当前是第几页
//             int pageIndex = 0;

//             for (int i = 0; i < maxLine; i++)
//             {
//                 // 取当前行（没有则为空）
//                 string line1 = i < lines1.Length ? lines1[i] : "";
//                 string line2 = i < lines2.Length ? lines2[i] : "";

//                 // 拼接当前行
//                 currentPage1.Append(line1);
//                 currentPage2.Append(line2);

//                 // 不是最后一行才加换行，保持原文格式
//                 if (i < maxLine - 1)
//                 {
//                     currentPage1.Append("\n");
//                     currentPage2.Append("\n");
//                     // 有效行数 +1
//                     lineCounter++;
//                 }

//                 // ==============================================
//                 // 分页规则：第一页 15 行，后续每页 50 行
//                 // ==============================================
//                 int pageLineLimit = pageIndex == 0 ? 15 : 50;

//                 if (lineCounter >= pageLineLimit)
//                 {
//                     // 添加到分页结果
//                     pageList.Add(new BillOfLadingPdfMarksAndNumbersRow
//                     {
//                         MarksAndNumbers = currentPage1.ToString(),
//                         DescriptionOfGoods = currentPage2.ToString(),
//                         TotalGrossWeight = docData.gross_weight_desc,
//                         TotalMeasurement = docData.cbm_desc
//                     });

//                     // 清空缓存
//                     currentPage1.Clear();
//                     currentPage2.Clear();
//                     lineCounter = 0;
//                     // 页码+1（下一页就是 50 行规则）
//                     pageIndex++;
//                 }
//             }

//             // 最后一页不足行数也加入
//             if (currentPage1.Length > 0 || currentPage2.Length > 0)
//             {
//                 pageList.Add(new BillOfLadingPdfMarksAndNumbersRow
//                 {
//                     MarksAndNumbers = currentPage1.ToString(),
//                     DescriptionOfGoods = currentPage2.ToString(),
//                     TotalGrossWeight = docData.gross_weight_desc,
//                     TotalMeasurement = docData.cbm_desc
//                 });
//             }

//             return pageList;
//         }

//         private static string BuildLogoDataUri()
//         {
//             return "data:image/jpeg;base64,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";
//         }

//         private static string FormatDecimal(decimal? value, string unit)
//         {
//             return FormatDecimal(value, unit, "-");
//         }

//         private static string FormatDecimal(decimal? value, string unit, string fallback)
//         {
//             if (!value.HasValue)
//             {
//                 return fallback ?? string.Empty;
//             }

//             return string.IsNullOrWhiteSpace(unit)
//                 ? value.Value.ToString("0.####")
//                 : $"{value.Value:0.####} {unit}";
//         }

//         private static string FormatInt(int? value, string unit)
//         {
//             return FormatInt(value, unit, "-");
//         }

//         private static string FormatInt(int? value, string unit, string fallback)
//         {
//             if (!value.HasValue)
//             {
//                 return fallback ?? string.Empty;
//             }

//             return string.IsNullOrWhiteSpace(unit)
//                 ? value.Value.ToString("0.####")
//                 : $"{value.Value:0.####} {unit}";
//         }

//         private static string FormatNoOfOriginals(int? noOfOriginals)
//         {
//             if (noOfOriginals.HasValue)
//             {
//                 var ii = noOfOriginals.Value;
//                 var numberWords = new string[] {
//                 "ZERO",
//                 "ONE",
//                 "TWO",
//       "THREE",
//       "FOUR",
//       "FIVE",
//       "SIX",
//       "SEVEN",
//       "EIGHT",
//       "NINE",
//       "TEN",
//       "ELEVEN",
//       "TWELVE",
//       "THIRTEEN",
//       "FOURTEEN",
//       "FIFTEEN",
//       "SIXTEEN",
//       "SEVENTEEN",
//       "EIGHTEEN",
//       "NINETEEN",
//       "TWENTY",
//       "TWENTY-ONE",
//      "TWENTY-TWO",
//      "TWENTY-THREE",
//       "TWENTY-FOUR",
//       "TWENTY-FIVE",
//       "TWENTY-SIX",
//       "TWENTY-SEVEN",
//       "TWENTY-EIGHT",
//       "TWENTY-NINE",
//       "THIRTY",
//       "THIRTY-ONE",
//       "THIRTY-TWO",
//       "THIRTY-THREE",
//       "THIRTY-FOUR",
//       "THIRTY-FIVE",
//       "THIRTY-SIX",
//       "THIRTY-SEVEN",
//       "THIRTY-EIGHT",
//       "THIRTY-NINE",
//       "FORTY",
//       "FORTY-ONE",
//       "FORTY-TWO",
//       "FORTY-THREE",
//       "FORTY-FOUR",
//       "FORTY-FIVE",
//       "FORTY-SIX",
//       "FORTY-SEVEN",
//       "FORTY-EIGHT",
//       "FORTY-NINE",
//       "FIFTY",
//                 };

//                 if (ii >= 0 && ii <= 50)
//                 {
//                     return $"{ii} ({numberWords[ii]})";
//                 }
//             }
//             return string.Empty;
//         }

//         private static string FormatDateTime(string originalDate)
//         {
//             if (DateTime.TryParse(originalDate, out var dd))
//             {
//                 var date = DateTime.ParseExact(originalDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
//                 return date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture);
//             }
//             else
//             {
//                 return string.Empty;
//             }
//         }
//     }
// }
