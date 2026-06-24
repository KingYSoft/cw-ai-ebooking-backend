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
//     internal static class AstroLineBillOfLadingPdfTemplateFactory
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
//                 CountryCode = string.IsNullOrWhiteSpace(shipment.shp_origin) ? "" : shipment.shp_origin.Substring(0, 2),
//                 BranchName = session?.branch_name,
//                 AsAgentDetail = docData.as_agent_detail,
//                 AsAgentOption = docData.as_agent_option
//             };
//             if (docData.pay_at == "ORIGIN")
//             {
//                 bill.PayAtDesc = docData.origin_name;
//             }
//             else if (docData.pay_at == "DESTINATION")
//             {
//                 bill.PayAtDesc = docData.destination_name;
//             }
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
//             bill.CountryCode = string.IsNullOrWhiteSpace(bill.CountryCode) ? string.Empty : bill.CountryCode.ToUpperInvariant();
//             bill.BranchName = string.IsNullOrWhiteSpace(bill.BranchName) ? string.Empty : bill.BranchName.ToUpperInvariant();
//             bill.PayAtDesc = string.IsNullOrWhiteSpace(bill.PayAtDesc) ? string.Empty : bill.PayAtDesc.ToUpperInvariant();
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
//             return "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAf4AAADGCAIAAAC8U3UGAAAACXBIWXMAAA7EAAAOxAGVKw4bAAAgAElEQVR4nO29d3wc1b33f6Ztb9pdrXrvki033GVsYzAhJJCEFiBAOjXc+3t+l1QghIeE5OIEkpAEEuByQyAQegBTjAF3W+6SbFm9911pe5mdmfP8sbbQSrJ1Rrsq9n7fL/+x2p2dPes985lzvpXCGCMAAAAgkaDnegAAAADAbAPSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCA9AMAACQcIP0AAAAJB0g/AABAwgHSDwAAkHCwcz0AAADmHn9I2N817AwKUx5ZatGWpxlnZVDADDJ/pV+S8Iif39vuqB7ytofFmf64fAW7PFl3SbFNzdIURc30x8WRerv3v492CXiKw0wMfd+y7GyTepaGBcSGKEr/qB/4uNc55ZELtMofrc2P8ePaR/zff/9kiyc45ZF/3VQK0n8BME+l3+nn/3aka8uB9sFQeDY/d2GK4e+Xly/ONM3mh8bI9sbB5w92THlYsV71g8r0WRkREAe8vPjioY5tBNJ/a5Et9o9r8gZbfKGpj6Op8kzQ/QuB+Wjr73cHv/12zf27m2dZ9xFCtQPu72+rH3AFZvlzY2FHz9TqgBDKM2tStMqZHw4QHzxh4dCwl+TIJVlJsX9cU58bSVPtHBEq0avSVIrYPw6Yc+ad9HuC4fu3n3q7zc4TTMSZ4PiA+50WO8Zz8+ly4cPiQQeRQNgsWr2Km/kRAfGhx+kfIbC86zmmyKyN/eOqe1wkhxUlaawamEUXAvNO+t891f9sfb80dwPgJXysxynO0Y1HLk2DHr+faG/0pRQjTZ9PPowEZ1/HCMlhaRpFuVkT42eFBXGn3UNyZIFNr4MFxAXB/LL1h8LiMyf75noUiDl/JPKo3ecJT702RAgtP68cGAmOJOGPBoi02GpQZcTsuu9w+DQYmRVTqAGF0PoUA31eBUEAZ2N+SX/HsK9z2E9ypF7BsDIFWsLIFSJSyQyz5ryY36IknRj2BsWpNyjJakV6EsT2nDcM+0JDLqILYZlFp2CZGD8u2aB+4apKkcDIuTjFEONnAfOE+SX9J5yBHh9PcuTOm1cslhlhdqRreNkL1VMeZuDoiiTteWEbCYalum4iE+36FP15tJUB2kYCfR6CeBuENsRjM2dUc2tzzLGfBziPmGfS3+cOiFPb+QsNqlSd7GCVPZ1EkTBmlWKB9ax+M1eAbxz2d7sDDi8vza4/IFmr+HJZKst87p7xC+JBO5GP1y/hZ6s7psxXYCi0Mc+an6w7xzGCKLWO+JtdAbsrEAzPrFNGwdJWg2qBWZuVpGboc/mlMMbekNDg8HW5gw5vUJphZ5FRwyXrVUtteqOam4kskEZ3oC84tQtHydBlMYfYB3nh/YaBIQKP0YJk7Zr85ElfCgtS87CvxRW0u/38lDkmsaFgaYtBVWHWZiep2XPOitMDG/G3ugJ2VyAkzOy0UHK01aBeaNFmGNXzf6U1v6R/XxeRa2txsl6vkLfJFSVp7xCR8dSoU2YkTeI3CwtSddfIz/e21A54Bgkuy7hzfXHK1eVpY5/pdQUGAkSbpK2dw1s7h6c8TMfSHyfrzyb9GON+L//bPS3vtA41uoMksYBxYYFZ+/8ty751adbY295YBFE60DXy4L62uj7XrP00KpbelJn08IbiJWmGuKv/yV4XycKi3KhOUsV6CQ8Fw3dsbxj0Tz2Rtmwonij9EsY9rsBvdre83+5o9QTRbC2HKpI0/7Es55vLsrizzAoJ425X4Hd72t5pt7e6g2h2YvYotMis/fHKvGsXpp9tus4T5pH0C6L00YCb5MiCNIOakzdyhzfUMewjOXKjTT/xN+MF8ZG9bY/vb/MKM55XfDZuKEkZZ4Y6QBYEQo5KwSxMP6sxd3/n8G0f1TcNEe0z4kjdsO/eTxsUHH3TosyJPhgJ4yf2tP6qum2En9WfJihI77U76t+t3X7N4lzLufZJ02BXN9EOdYFNZ1TGegn3uYIkuq/hmCLrJF9zV6v92x/Vt44QeSbiyIkR/39+1qBgqFuWZE1qnt3Rav/WtlOEV33cwOi4w3fHx/UsS19TkTaf6wLMo/vSyV6XyE/thtUwdJVVL9cW3+EJtbqmTlJHCK2ekCAjStIje9se3d86h7q/OceyPt8y9hkJ461kd0pyFpl1GuUkoXsY4yP9rpveOzH7uh/BJ0j/vb/dPcFLHxalp/a3P7S/dZZ1f5R2u/eF2t74mv78IeEoQTIXhVCBzaDiYvXxHuwkWkBkariy6FAijHF1t/PW90/Mvu5H8AvSY9Xt7gmJnxjjAz3OG7fWzbbun8HFi7/a28oT2K7nkHkk/Xt6XSQXkJqjl6bJDjNodwcGglMvbViOyZ1g7jg14PljdZsww4bCc5BmVD96SbFZE5VF6fTzQ/G+5Nac5T/Wz4uP7Gppd87NFR6hdsTnnmDMOTHgeWh/q2/ufhoJoYNdIySxMeTU97t5gm+kpKnVVl2M60qM8cdkCwirTpUVLf0+XvzVnpZON9GKaoY4MeIfnrBlcQXDD+1sHiDzk88QRx3ewBwtRwiZL9IviNIBMlt8ml6VPpkt/tzUdDlJrJCLjepMdZTCipL05JEu59z9ipflWN65ZvHSNOO4i7zTFeiJ71VHUZVnKQnQaPe+2TIUz8+aBhhNXFw/eax7KDAHfpexhAmCa2Wxvc8VJthGKFlmaXqsPl6nn+8ZIVoaL7LqVNGB/x1O/9tt9hgHEDsTsy+P97s/aHfM0XDOgNE8NvageWTrH/bxrYNE0r8hZTrT/VOyQjdFyTqzNsriMeAOHu0jCqBMVrKmmA2vo2g5JtOkvrE49crSFMNkrrxGV6CLwESLKJStUSqZqadhsoorMU5+T93WNETi1FXSVJZWKW/GY+QIhYcJ7qwaJauNNka5/PzhXiJjhVHJ2mT+NKKEW30hkuVCgUUbx2gOXhDrh7wkN5Nkg8qij7UoU9uIv99DFCmwIWN8FOmnzeSzQiFvd4KRIyQME5h/1QrGoBlfU2hb4xCJU1fN0BkahdzpOhQMOwkKCWtVXOz5FjPKfJH+oWC4gaxo2jL5hQPdAZ7w5BVWnSragTwYCHd5iXaO96/Ov7xg8tC3aaDhmGS98hyW3Ppet0Qwv/N1qme/WJGmU015pIKh0ifLC5UwPuAgWhhW2PQvXrmAQjIuJgnjBz5pfL196sXjEpNaFX0D63YFnGRL/p9clPOV0lTyUSGE7AG+6l+H0VSGFwqhAps+jt48VyDcShawe3nq+I3gNGhyB/sIDKEMTVVE7zAkjHeQrdXKk/UvXrlAVo6khPFDnzX+q3XqWbHIqFZHB2VIEj5AZuK/KMP418vKZE1XXhB/8knje11TB8utStIw83vZP1+kv8sZGCS4jPUKNm+yMINzU9frDhKsIGiE1k1IVmx3BXoJFtcGBbMm11KSopc7tmmzu5towVuZrFuWYYqlcJvdE+wkswlckmYqlZntGRKkJjeRC2FJqlEVvYw66fT3k9QvotCVJSlyfxpnu2NK3UcIGRVMWVI8c7+HguEaQuXKjkMy18lel0Cwci8zqi3RhtARX6ibzNW0NsVQlipvVvCi1OwkWqtNnBWD7kAfWSL0JvnT1RkIN7uJBrY80yS33MAsM19s/dUdU99IEUIFemWuzMrDGOP9Q54AwWVMsfTE+reHyOIfyoyatAkbz5kjwAuHyQSiJMWgi80M1eIMdBN08EAIVckXI28wXDcy9bXEUKgoRc+OWfVjjE8NeIIEQRT5OpVNfgLgbrLf3armKs6eADgNOhx+J0G5EauSLZTv8ZrILrJMmspkvSE6k6bdGewmczWtk59v7AsJxwhiChgKlaQauOi9YMOwf5CsIsDaLNkDGw7wjQTfmmOo4hTD/F70zw/pxxhvI9s8phvVKTLtm7wgnRrykHhpKwxqvTpqdYwx3kFm6M+xaK3a2ZP++n53iMDgyFJoVcxBIC2uwABBnhTHMvk22Zuemh4nidnKwDHLzNpxX+QgWfD74mSdlpM3z0UJ7yOzupj1qjRjPIsjHSLbzGXqlNn6qY1454YXpENkprxcm04dLf2tnmA/waxgGbpEfjxeTY+TJF7WwDFLomcFxrjRFXQQbPE5limQP12PdTlJyrknK9lFSZr5HNQ/X6R/2BfqJ9ujlVr1qqnqC47DywsnyYogrp/gyHIG+BaygVUk65UxR1iT82m/m2TBy9H08glfSi613U6S2MUlJrVNvlnpA7I7q17JlUdbbCSMdg0SRSUWpxplJwB6gt1kNq511kkSAGOB0ICeYtLEfstp6Hf5Ccq+qhlqjXW8P6Ou20liKVpgUCWrZc+Kj3qJZoVOyVZMkO+arhGSLIsVZo1JppIghD4im65JGkVRXPeCM8G8kP5Tg14nWf79ZvnRbI6QsJ/EKEmhRdnjrT11vW5/iCis8wr5m8dpExakxiEPyfy26JSxF+zcThYcVWrTG2UWFQjyQgNZjlh6ksYUbU9rHfSQ9BBXM/Ryq+xifC3uYBuZNWPthDkTC/3OQBeZjXutTX+2AgbkfNrrIplFKpZZMmHlvp1sd1Jm05tkLghCYaGeMM7bqDHrxm+1CadrZZpBK7MYjC8YbibralCUpJv/XQ3mXvoxxsedgREChaUptCBDtvS3DnpFAttIspIrMo5PVtzv8HkIMng5hq6IOcKaHHco3DRIpJibUmItL+MJ8KcIxIhCqMiqU8qMZhvy8YSuwssnfJF9ZFe4lqMr5e/r290BklpA3GQJgLHQOOwbISvKtCrm+SaI0jGyKFK9TpkafWkEeKGG7IfLsurUMnfDQ17SWbE5dfys8AXD9QTbdIZCRVbZ984ed5Awk2bjDJR1ijtzL/2ihBv7XST5kCVGjVH+vXRfF5FGpGkVRaYov1lYlFoGiRbXKyza2PPpyRkOCUfJro0VMa9J6/rcAsHNT0FTVTbZToVuH99IFi+xLNqBLEn4UzLDiEqtyLXI3nrXdpMlABrUqfFb3GGM65x+O4GdGjF0mXwD+jhcgXAH2ZbrCzbDuG1Tfb87TDBOBU1tlB/52u3nT5HVXLloQlDG8R4XSaqBjmVWyveBtXuDHSRx3hRaGo/gq5lm7oM7w6JE2Bd0dZpBIfNGLYjSjiEii3BmkibVGOU384XFo31E751GqEAstNt9JPYxA8cUyg+EHcfufg9JZinH0kvkOxUWWLW7b1w+pcjSFBoX0ev0891ksnWZzTANW/zHZA7kkhSdOX6NaiWMT/QQuVVWm7UG+XbqcQwGwnVk/oyVOeMVdnefm6R1NsfQy+TPila710NwX0lRczkT0lA+IXMSaJTsOcoUno36PjdJoGCBTpVBkEYz58y99AcEiXANa9SrWp1+GfdqCglBYYgsmasqefwezcOLNWRVa1QaZeOwT1ZuyDlgaMqm5vRK9mzftJpMmDJ1yiJDTFMwJIgnHR6S+jhFBo1RZtAtQkiv4iqn5YUe9PPNZD/NSvmRhW4/30QwZyiESqxx6JA1iohRNdlSozJFr2Jj3a93u4iMWkaOKYhu+x4WpFq7l2RWZOlVVvn5xofIpnehUZ0a7f4JhsU6Mlt8ilrR6w8jsqbWo+wkK5RbYtYkzXtD/7yQ/oY+d5CsIubj1e2PV7cTnZSmLkkzbSxKNtNUD1ku7sSCnc2DHsKBPbyr+eFdzUQDI0CtZDemGn6xrnBpVtLEXCFMHNmSYoy1a6srEG4mcyqsi7lhiCx6fKF239Q/q4qlp5FkV9fv5okCZ6kqWxzyaUcJ8MIhgmU4TaHiVEPsPt7DXSMkRq0cvTI7OivCHQy3km25Lp6Wq2kHWTm5LIvWGj0why/Ubifaxxwb8pQ+vUvuwAjJTzEYQPpJ+ITsJk+CRcktTzdsyrZ8vTzVpldxDPXU4S4XwWVsUHE51vEJMm2OuSlUGQgJWzuGjw0e/Z8rF24uto17dcAd6CZb8K5JNsS4JrWHhOMkNgEKLYtroMuUHOkkkq1CnSpbfjLXXrJMMYahl8XV0Hesy4kIKsEZOWa5JdZcDYTQp2RxihlJ2vRoH68jJBwjywaYaCmakp4RXx+ZK7VqgimvLxCuJ9vizxwsha7PtZwX7V3nWPrDgniEbI92NmgKWVVcsUV7TX7y+gJrYZJGp+RGr4vjZCFoy8wa04TQb7XMPKD40hsI/3xfy8V55nE1hRqHfYNkG9VV8qOhxtFu93oICqslK7n82LYXctlLJltZSeoUmdIfEsRTdiIbV5lpfAJgjOztJ1rt6pRsqS1WF86wN9ROppKLLNpxCSudI77hCSXyJ2JWsPny843rBr1egrUaQmjlhBin1iGvh+y9M0dVmmll7vnR5XiOpd/u5XtjKDq/Ic34hSLbpTnmRenGSb15hBlDZTb9xGoHlZkmxNBo7vottDp8DQPeRWOs1RjjeldgiODCQwxdHnMQyEGy4KhMnTLXEGsJSXJ8IaGWbM6UWnRamVtvT1A4NUBkzaiKq42LF8TDZGugLL0qOeY83ia710VW+W6iKe8QWY/rDJ0yV6arCWN8dNhHJP0MXT6hLlA1WVGKmSNLr/zlJcXzvGDnKHMs/R3eIIlLbSwmBbsy1bA5z/KVYlu2WcvQ1Nk2v8PeYA/ByRkKldmi6sNEKLJof7wka8vhjhnuMn1WBAl7J5RzqSGzdawya5Im67dFjihJ75FZXW0mTZph9lb99f1uN1nw+6Z02QYZRyh8mMzGtSSuNq5BT6iDzE69KT3Wz8UYHxz2DRJUCkI0tSjaqCVhvK2faDmVYlLLdTWFwlI9Wb+mDcl6RbSjW5Sk98h8YDNESbLuH1+oWCY/rGCumGvpdwUcJFMQoWQ1l2nS3FJkq8qzFJs1BhU3pbnzSA9Rb2sNy6xOniT6WMkyP6wq4EXpX42DQ8FwKI6dmMj6+SlZelzBIkxs61hgM2hiSzUYcIc8ZFXbViXrmNnqQI0xPjLiJ+qcQ6FF8ut7twx6g2QJgIVn6W0wPXr8fDOZjXuJ/C81DgnjlgEPSS2ahSa1IXo37PAE+8nGudyq4xh5MzAgikfJ0jUuSh/vQO51BvxkAR2IilcsHqIQMjB0sk7x5fzku1bk5pvU8z+Ta5Q5lv5jZD7eUrP2D5tKL841y6qTs2PATWKsUSqYs9lGkjSK32wu+96SrKMOX7y68GGEnz/adZggGVWtUeaYo/QlEBKOEdg6aAoVpYxfFsmlZdjnIFtcr4vZqUCOJOGWIaJUgxyd2iw/3vQgWZJwulZRYIxn7HbnsN9JEMxuVrHZplhvOYKEj5LFvy9PMSijb+rNw/5hsllRJT/f2BUSagm26TRFlaQZx3lST9m9LoLCHgihX11SbFDHxz7JUihPyS5K0dsMqvNI9CPMsfR/QpbMtTzDuDHfIis3xx8KN5CtIFZZ9OqzJ8iwDF2aaiiVWXD8HDi8oTeOdpEcuSlZz0XbDQ91jpDsGPQsvXpCvS1ZYIyPDfuGCDZkGo4pS5u9TW5IlA6TLRc2Zhg5mYEWoiR9SGbjSk/SpMRV+vd1EDUULDdpMiZUrZGLPyzuIKhLSiFUkWEaG0WKMT4y4iMp2Mmx9EL5po9jnU6S6Z2q4hZH18XEGB90+Ehi+cxq7gdLsnQxJ8RdAMxlEMuwN9hOlse/1KKTm5M5HBCayaIzY4+EkUWfj28jy1NfHr1uwhjtIQsCUSvY8tSYmsZgjOp7XUTFDJI02pjTi8jxC9JegkYFFEIL0o1y2yT1OYMuwqptyXqGjtu3liTSouWZZq1FE+uKtaHfTRK8YOSYhaZxCouaet0ks6LSqNHLtzcSGjPNWi5/XJaZKDWS7WPWJuvlLgguVOZS+k/2e4MENWMRQqvkL7rtIbKOjxRVNrvS3+MPtfsJjJI0lR8t37wg1jiIgk9yDWqL/Hj2sUgIHyC7lipTDLMZBdvh8AYI9iJ6jik1aWQX7HT6h8isGavj6s0b8gSHydwqi6w6LuYb7X6yrbZByZZHF6fDCFWTzYrFKXq1zEAXPiweGSaa3jlGjTl6eodE6TBZYfbF6QaQ/ghzJv2R5llekuZZzCTNs6bkZK/LT5CLW6BTFutnNSa9rovIaFNhUOdFm6oHvaEWsrXhpTHX6PcGw0cInAoMhcrSYk0ck8WudtLmWQvl19SsG/ENEdiL9QqmOK6dOI/1uz1ktcE3y78QxiGI0i6yWZRmUGVEB+b7eWEfweKDplBFulFu+4oup7+PLGZ30wQD40ggXEdQsFPBUAU2Ax2/7dp5zZz9L/CC2EBWdH5JkmYaXVD2kS1tMgyqdPllRmJhL1mdlhyT2hot/T0Bvo5wbRjzmvR4twsReLX1HLvUPHstKUQJ7yULfrfolBnyGxXUkOUxLDVrdfEr1Ho6mF0kKI/K0KUx52oMeUO9ZFXbLp7Qt7a2l6wuJscsTpI9K9o8oW6yxopLs8Zv0491EVVatSq5xTE7yS8Y5kz6fWHxJFnuzBr5uTOiJBFqRJJJbZrFnrq8IB4iM9pkWnT66M4nXQ5fkCCo0arismPr34Qx/pTs/qRVMOUxZ5aSM+wN9ZAtDNdYZdviMca7eom+dblNH2Pg7Fh4UWoe9JBEjy0za2OM2kII9fj4VsLozOgFBMZ4L2HzLI6pSJE9K1ocPjeBn9amVqQbxvfVIGyeZVSzBfIreF+ozJn0j4TEvSMEIkihhfIrpXQ4/A6y+f2lFONsFtxoHPD4yULQNk8ofbWbrHN9iUmTG1u2Z0iQ6sjaJGWZNOZZrE/b5g60kiUArpNfPcYVCNc7p14OR1qBx9HG5Q+LB8kktWqycn5yaRvxDxLk8eqVbF60xSwsStVklqIMo9omP8VvP9n0XmLVWqPrZwR4oYmsnFyBWaeLa+2N85o5k/6WQQ8iMPRblVyJ/Gl00uEbIcsUuyjmBBlZ1Dh8PjLP9rLogUkS3kEmx5lmjTm2BvF2b6iDIIoGIXRZ/GJeSej0BAcIZEvFMXnyDf1HyMoA6DhmlSWeGx1XUDhJEOfG0FRxmiH2RcqRLiKFLTeo01VRs8ju5TvJZsUlKbKvKUnCH5LdV3KTdfroLLM+d4gkaR8htGl2p+s8Z87iWw+RrXRsaq5AptEWY3zCSbR51CqY7LObqjHGGCORJOuRDAnjWoc3QFCd0aLixnnYhjxBJ1myYoVJIyAkkJUeohHiJlTC6A7wp8iCbpfMbo+a411Okt+iTK8ycywvs/jSh2Q2LjXHlMXVx3uyzyUQTAmrgi3Rq8ISRiRWbYQYimImbGcxxtvI4oNzzRpL9AKiO8CfJFPYaRQ07XcFPARVuBmEFkyI827zhloJ3osQqkgzyp0VhFAIsWevKDM/mRvpF0VpG1nuTIpRnS7Tci2IuK6L6L6yPsWgPovx1BcS3m+1b28arB3wOHghLvIvIdRLWnzGOG5rXz/kdZMFgTx4sP3Bw52EQ/pSqvHfNy0b92T7kNdL4FRIUXO5s+s0+4CsDmudK3DJSwcVcoP6yX6ahRadIa7OoY/IdhuDIeHr79bqiR0Yj1QVXLs4c9yTw95QD1nb93KbYXzBTrvPQ7CTNqm4bLPsWXGwx0kiyhxDbZyQJNzQ7w6QFez87nt16pmpOGJWsf++fql1FitZxc7cSP+AOzhC2DzLppcbjBWWpANk95VF6aaJRltJwieGPD/++NSOXpdvLmrAshRan28dt2I75g66yPrGoLCIEOmwl03Wpo6wC1ihUZ0ec3oRORLGHWQBTmFRaiM7chp8ucAax7NJEibKPkEIY9xLWKMGIRVDFU7WjL5uwOMnm9KXTgglOkhYc8WgypI5KySM99q9JB0ftQquaELcURNBZnKETrLNwTRYrTMmxZZJM/vMjfR3uIL9ZIFc00i1dQbCTZ6pLyclQ5VYteM2xRjjI32u69+tbSNrRjET5OrVl+Zaxm0ew5IkxbF+HEIIoXSd8gtFtnEfhDHeSejNM2stMRcVkAHGVLz/B+SSa1Ctz4un9AuSRNL1Xi5fyDYXTFh6Y4wPDfu8BB9H0ePjgzHGn5ItpzLN2mSZIujnhXYyP+1yyyQxTnG/LuRCU9Q3F6THMbt7dpib4dY7/QMERee1HFM84SY/JQfJyhqbFOwi83h/XY/Tf/PWE3Oo+yxD/3R1XvGEJdtSo9oUv4BChBCi0L1Ls1dNyADodfoJSzNW2fTT6Hg+bWiaXiHffxhPKPQfa/IXTLaanjYKlimUHwJ/bkwaxUMXF+knNCrgBamx302SSbM0SaeJdqUOuIJ9ZO6fVTa93HxjZ1CoJVttrJusUPaS7KR4VeKcHt8oTrm+Im0uRzAt5kb6a7qJUjAqTRqjzEJLGKNdhN2OVFxhctRVJ0n4uWM9LbF1DYuFJAXz0LrCGxamT3xpTY75ouy4df9hWPq/VuTdeVH2xJfqBr0eklYw8S5mQMIdF2Wb5ig4T6NkH1pTcMfCjLiHAt+9ODMlfnazLIP6yc1llZNVzfSHxeNkK/e1E7baJwY9JIb+Sd87JfYA30hgoONoqmSyEJ3NedZLM2e1P+goHE1dnWf99WWlJvUsbn/jxNxI/z6yFIxSm84woXnWuQnwwimySiDFJo0uemUkYvzXk30E0RbxR0lT5cn6Z75Q8eOVuZrJ7nZqBfvnjcVVORZFbNKjoKkCo3rLhuJHLi6c2DwaY1w74sEpLZAAAB5/SURBVCeprkGzdElc178kXJZneXxDsVY5sa3OTEEhpKSphVbd05eX/WRtviq+Gy+EEEJlKfq/bi5N0yvZGOJDKIRULL0h0/T6Vyq/XpoyaaiJJyzWkPh4KVSWPt7aU+P0ewgsRTRDl8kPoKzrcYkEm5EMjaJwsoSVDKP6d5eWrZjdumwsRVnVip+syH3mywtTY26aNifMja1/U7Ht4nzLlIdtyLPKLeEQlqTLc61l1qkjryeuFDDCN5amyPq4OEBRCgV7mU2/Js+iOOeXLUrWf/r1Ze83DO63e3my5IBxcBy7yqK9pMCqO0vbQgnjIqP6/6zMnfJUGRqFWjHbjegULHPb4sxNOZZ/twy1e0NImvHemVolt9aqW19onbk6RQxNX1WetirT9E6z/ZQ7MJ2GoBRKUis2pZkuyjKdo2cOFqW7l2ZNeTINy1ySlTT25iFhXGhQ/Z8VU8+KVLVCK78eslmr/C+CKZelU50tF3dhmuGTW1a832w/4PCiGfCdjIdlSg2qqwuTreen6Eeg4he2DgAAAJwfnGdeaQAAACB2QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASjrmp1w8AspAkKRQKqVSqSZuQzAkY42AwqFar43VCnucphDjFTPV7wpLkdDqDgUCk26UlOZll4fJPXOC3vwAZGR4OhkKRxwqFIslkopnZbqtCTiAQcLlckb4RZrNZqRzfrbCnq+uFF144WV+/eFHlzd+4JSU1daaHFAwGR0ZGIo+NRqNGM77FeU939/8891xTS/PiRYtuueUWa7Itxk985+23tr7/AUPTV1111eYvfCHGs01KiOf/+vTT+/bvRwjpdbpHf/ObzMzMmfgg4LwApP9Cw+V0/vQnP6k7cSLyZ3ZW1u8ef3wW5HLa7Nm969eP/jrE8wihx594/KKLlo87YNvHH7/08ssY45ra2pzcvGuuvXamh1RdXf2zn/408vinP/vZFVdcMe6A995991+vvooRqq2pzcjIvO7662PZjoyMjPzlqae7ursRQn39/StXrzYa49+AHmPc39/f0tqKEDIaDOEwUQdm4EIFpP9C48SJE0ePHfP5/ZE/XW738WPHZC0khXD4ZP3JPbt279u3V6NW//7JP01ciccRPhx2ulwR6Rcm666nVCoYhhEEgaZprXbyFn3xJRwOO12u0ccTDzCZTDRNi5LEMIzBILsb7TiUCsXo/7BSpaIpCiEkCMKp+pMHDx7at3dPKMQ/tmWLLWXWu4cCFy4g/RcaH2/7KKL7FEVhjDHGH3304abLLmOIbT4ej+dPf3xy7/79CKGFFeUzPN6p+eKVXwoGg8eOHl25cuXaqqq5Hg5CCF1x5ZWhUOhgdfWaqqq1VVUxeiA0Wu3Pfvazt958k2boa6+9Tm8wIIR8Xu+Wxx47fPQYQqggLw8aqQLxBaT/giIQCHz62Y7I45yszPbOLoRQTW1dW2trYVER4UkkSQoGgzM5THkYjcZvffs7cz2KKPR6/S233XbLbbfF64QXLV9+0fIoSxfG2Ofzxev8ADAOkP4Lig/ffz/in1Qplbfceutjj20JhkKDQ0P79+8vKCwcXZyKorh396633nq7+tDBYDCEENJpNZds2HjHXXe9+cbr+/bta25piRzZ3tl59x13qFSq733/+3qD/vdPPBHwBxBCa9auUapUL7340vDIyGO/+c2adesQQkePHHn33Xd27tzpcnswxkqFIi8n59rrrtt4ySWGGIzXe/fsef655xBCSpXy7nvuKS0r7+zs+N1jj/n9AYTQtdddFwqFXn755cbmZoqiUlNS7r33B+s3bOQ4LvJ2t8v11ptvbn1/a0trG0JIrVYvX7r0+htuWLl69bSHtPWdd9566y2EEMdx3/zWt5avXGkfGvrpj38ceXX9xg1Wq/WFv/+9oamZoqjszMy77rrrouXL337rrTfeeKO7t5emqaLCwrvvunvl6tU0TSOEfvKjHznsdoRQZlbWgw899Mo/X/rggw+6enojJ+zr7//RD+9TcIpbb7ut6uKLEUJdnZ2vvfrqBx+8P+JyY4ytZnNVVdVN37g5Nzcv8iuLoniiru7JP/7hxMl6PhxWq9VrV692nbFiAQBI/4WD3+fbs3ePKEkIoeLiosrKRTnZ2Q1NTaIovr9169dvvDESzCcIwgdbtz7661+7PZ7R9waDwbqTJ4OBQGNj06EjR0ef93i8Bw4dUqlUX7vma4iiqg8e8vp8CKHevr5B+1AgEIxsNSRJ+ujDD3/3+O/6+vrHnvNYbW19Q0N1dfV/3Xdfktk8ve9ldzj2VVcjhDQa9TdcboSQz+erPnzY4/EihLx+f3t7u8frjRzc1t7+y0d+mZKSurCyEiFkt9t/8+ijn3z6KX/GZB8MBj/avr2mru6BBx6oWrcuorxy6e7ujgxJqVBcedWXI/EzkWcQQu1dXT6fz+12R/5saGr678ceKy0p2bl796jn4HhN7f0PPvDcs8/l5OYihI4eP97T04MQKnG5EEJtbe1jfwV/IBCx/GzevBlj3NjQ8OCDD5xqaJQk6fR4entfefXVw0cO//nPf0lNS0MI7dzx2a9//Zvevr7Rb/3e+++P3g4BAFK6LhwGBgf37z8QsfKvXr06v6Bg4cIFkZdO1tcP9J8W5d6enr8980xE9y1m8x23337H7bevWrFCwXEIIYNBb05K4s5EfHMcZzGbLRNiLju6uiK6H6G5sfHhhx+O6D5FUTlZWeUlJWqlMqKJWz/44JWXX56hb11bV+fz+/NysjVnQuztw8NvvfFG5PE//v73Dz76KKL7CyrKb//+9/Pz8hBC/QMDf/zDH3xnbhjxpa+vz+fzFeTlMWfuKz29vds//VQUhKyMDOWZyP3BwaGPt3006Rl0Wq05KYk9455hGMacZLJazGq12u12b9my5WT9KUmSWIa5ZMOGO26/Xa1UYoybmlv+9te/hsPhocHBJ554YlT3U2y20uJipULB8/xMfF/gfASk/8LhvXfeicSl6HTadesuVigUl23eHHlJEMXXX38t8nhkZGR4eDjyuLys7Oabb77r7rv/8vTTT//tbympqT+9/4FXXnmlovy0d7ekqPDd99575913V68d71/9+vXX/fPFFx/fsqWgqPBfr/5rdN39w/v+67XXX3/x5Zf/9Oc/paWmRvYZL/3zJf5MqkF8SbZann7qL6+/+dZjjz02Gv/T3tmBEGo4der9Dz6IPPPVq69+4R8v3n3PPY8++quIx/tUY2PrGbtWfMnKyPjzk0+++vrrDzxwv+LMQttoNPz16afffOut3/32t6NHdnZ1T3qGO++557XXXivIz4v8mZOV9eKLL3207eMrvvSlY0cO7z9wACHEsuyDDzzwuyeeuPOuu+68687IbebAgQNdnZ27du6MhIoihC7btOnV11775yuvPPO3vyWZTDPxfYHzETD4XCC4nM59+/dFHlstFrPZ3N/Xl5KSakkyOUacCKHq6oNDg4PJNpvRZDKbzZGbxN79+++8887Vq1ZtvvzygoKCSCopx3GjZhCKojiOm2goyM3O/sF//KfBYFhQWTk8PNzY2BR53mQ0XnPtdSq1GiG0ZOmyVatWvvnW2wghp8vd2tJSWh7/eKGqtVXLLlrOcdzqNauNRmPENepyuxFC/f39DocjkrzqcNifOKO5o3aSmprji5YsifuQVq1Zs3LVKoZlc3JytFot73QihCpKyyLehVVr1igUHM+HEUJjbW5jYRiG47hR38zYX6G6+uDoYTXHj7U0NyOEOrs6IwePOJ0Oh+NUQ0M4LCCEFBx38ze+kZSUhBAqLStbV1X173ffjfv3Bc5HQPovEE7U1bW3d0QeD9ntd9991+koEX8g8mRDQ0Nzc3OyzZaZmXndddc9tuUxScKiKNadOFF34sQ/X3n5e9/97k033awiq0xQUVExusQWwuFRE3ZWRsaoaYhl2ayMz/NFZ8jakF9YGNFEjlOM3rEikZD+QCCSLiBJ0s7de3bu3jPuvaGZ2YioVCqGZRFCDM2MDkmlUkUesCxrNBiG7I7pnXzIbo88EAThtTffGveqKIo8zzvOHGM0Gs1nXCxKlSojK2t6HwpceID0XwiIovjBhx+OLiG9Xp/XOz4uMBgKvffuu6vXrGFZ9sabbszNzX311VdramrsDkfkLU/+6c9paelXfPGLJJ94tvIvwVBUVOjwmXIIkZWs/G8WH2iaLszPnxhllJaePkcjmj40fXorwDBM5YIFTPQPoVap9Hr96J88z4vi6Sy5UCjU19Mzu4MF5i8g/RcCAb9/165dkcc6nS4jI2Ns4Ep7e3sgEEAIHTp8uL+vL8lsDgWDVevWLV6yZHBw8OUXX3zz7beDoVA4HK45fnyc9PM8P2UykU6vN1sskcdtHR31J0+WlZfTND0w0D9aT0KjURcQJBb4vF6X0zn6J0VTGs3003f1er1Go/b7AxjjVatWfe/73x99SRTFUCg0Ouxz4Pf7o4ZEUVqdbtpDkslplRcEYdRIlZV5euXOMMwNN1y/Zu3nCWXBQIBmGaPBOHpL83g8NTU1efn5DMP09/VVn4lBAgCQ/guBnTt2RBbvCKGNGzf+34cfHrsY/M97793+6acRW8Ghgwdz8/KefuqpjRs3Lly40GpLzsvPZ1kWhUJjjeCjtLV3vPC/zysUypWrVp7t0zUaTdXq1Tt37oxUYrj//vuvvuoqg17/2Y4dtbW1kWOq1qwdtXicg7889ZRxTF0EvU535513yv//OE1+Xl56enpzcwvG+K1//zs1NbWyspLjuP7+/qNHjuQVFnzta9dMeZJ/vvTSto8+j8PRajT33XfftIdEDsuyo7aavv7+F//xD5stecGChes3bHjmuecEQeB5/vnn/1cICyWlpWGe7+jo2L1nz/U3XG9bllJaWqpQKHielzB+8sknhwYGjCbjto+39/b3T/WxQKIA0n/e4/f7P/7449E/N1+6aZwRYNOll37y2acYI57nt3/yyTXXXHPw0KHPdu4cd57UlJSrv/IVhJDFai0rLz9y7FikwM4fnvyTSqXKysq0WJPPNoavXXftrl27du/bhzFubmn57eOPj321orzs7nvuIfkuDQ0NY/9MMplGo+OnQXpGxne//Z1fPPxwIBh0u93/vWXL2Fd/8IMfkJykta2tta1t9E+DweA/Ux9pRtFoNEuWLt1fXS1JEh8O/+8LLyCEfn7//V+++upv3Xbrc8//ryiKpxob7//5z8e+68orr0QIrV+/fnFlZfWhQ5H7/ZN/+Uvk1Uhtj1kYPDD/Aek/7+nr7e3o6DCZjAghk8G4dELly0WLFhXm5w85HAihxoYGIRw2JyWFeF4QhIgcqFWqrKyse++9t7ikJPKWG2+88dDBg20dHRHfLMdxHKdgGMZkNLIcGxGmsR+hUCjvf+CBZ5999rMdO4ZHRiJnZhjaoDcsWbz4nnt/kJeff7bxKziFyWgMhSdxAhsNBpZlFRwX+XYatTriY4iMJOI8GJtwYNDrI0fq9adtMpdfcUU4HP6f55/v7e0dLWStVCrMSeb0sxv6OZaNnGciep2eYRiVShU5QMkpFJwCIURT1Ohb1NEeXVESIxG3Y79XWBAie4jRkfuiR04zzFe/+tVDBw8eq6mJuKNZllEqlUqV6jvf/R7Phz/atm3Ibh/9EVUqZYrNFtko6A2GH/7wh0/8/veHDh2KfGuNRrOgvFylUtXU1SKEjHrD9HLZgAsGWAWc93g9nqbG04mdOp2uqKRk3FXN83xrS7PvjOM3Lz+/t7e3s6srGAxijBmGSTIaFyxcaLFaR9+CMe7t6Tlx4kQkWt9gMKxYvpxl2aamJlEQIjuDnNzccWXLBCHc1NjU1t4WyfZSKhRpaWkLKysV52w/Mjw83NHWNtHWhBBiOTa/oDAUCnW0tUUUv6CwUG8w+P2+xobGyEgys7JGS1LXnVFJtUZdXrFg9Dy9PT31J086z2wgjAZ9TnZO0Zn73EScIyORoMmJMCxbUlricjp7unsiDuScvDyz2RwKhepqaiLH2FJSsrKzEUJer7e1uTkS/pRkTsovKIz839bV1ETuqaakpILCQoRQbU0Nf3rkmvKKitGPGxoaPH7seCRWVa1SrVixwpqcHLH+t7W2NjU3j/6IJqOhqKg4PSNj9EfxejwHDhxwezySJCVbrYuXLLEPDY4Mj0T+Y0tKS1WquPWZAc47QPoBAAASDtj0AQAAJBwg/QAAAAkHSD8AAEDCAdIPAACQcID0AwAAJBwg/QAAAAkHSD8AAEDCAdIPAACQcID0AwAAJBwg/QAAAAkHSD8AAEDCAdIPAACQcID0AwAAJBwg/QAAAAkHSD8AAEDCAdIPAACQcECDRiAOiBIe9EfaH1IpWgU9pntXWJScIcETDLfbfblWrUHFWdTcaCcpjPGgn5cm6xekV7A0olx8mEKUWc0pGDpy/HAgzEuSkqbNGoUgYXuAj243RCWrOZYZv6bBGDtDwog/3G73Klk6y6xJ1irVHBN51ccLbl5ACDE0bdN83lPMHQz7BHH0T46mtSyjVjCRE/b7QmM/V8VQegXLMrQ/LLpCAkI40rjRouK8vBgQxbHjMSpYjYId9PEiHm1PRiloSq9gFSwsyIAZB6QfiANHu0aWv1iNEEIUqv/mmtI0Q+T5kCD+ekfzX2p7BvynW++WJmkPfWe1VnF64vEiXvTM3oEoDUUIIZpCj6wvTuPYb207aVCyH9+0fHmaESEUCIs3vHx4e7/ry5lJ/751ZYcrsOL5fcOB8OgbWYqquW1VWXpUZ91gWHz5VP9v97XVObwInz7siUtL716eEzngl580PnqkEyFUmKyruW2V+szwfr7t1BO1PaPnydAq16UZH1hfWJ5iCAhS+h8++3zANFViUN9UkXb38py3m4duf/8EL0qRt+y+afkvPmt8vmlw7JCevazs28tzLv5HdYPDe/opisrTKa8pSblvdZ5Nr4rtBwGAKQDpB2JFEKXf1pzRR4xeru9/MEVP0xRCaMvetkeq2wSMis3aoiS13csPBcPjmvAW6pUGhkIINbuDGCGzkrUoWRohi5JFk/TrnRyrkk1SshFN55jojsGi9H93Nm853MELkpKly41qiqLq3QEnL0QOsHuCb7Q7Io+HXIFdnSObC5PHnkHL0CVmjSDi2mHfy82DzmD45euWcOzpHUOqmss1qLu8wXqn/xf7Wi0qLsesyderTjn9iEJFSZrRVTxHU5kaBUtTCCGDghk7+AKjZjDAt3mCvzvcwVDol5tKGGibDswkIP1ArHQ4/XU9IwihTL2q2xP8sN1+uzcrzaAO8MKOnhEBo2y96vkvVqzINDm8/Em7VzXGGsMx1AtXVfIiRggten5vSMQ3l6fdvTSbQihZr3z7RD/hGL5ZlvbdZdkIIYpCWUmasS8d7Br507EuXpBKjOqHNxavSTNSCJ1w+i3cabvNns6RXk+ApSiLhhvw8Vubhy7Js4w1GeXrVf9zxQKjmrvhjWMHhjxHHT6fIJnOSP+Xci2PXFJydMh7xWtHBAkf6h751tKsuyoz7t3ZpOGYn1UVpBhOL+FLjeqnr6gwqxUIoVS9cvT86zNMj28usweFpS8ckESpts8tYsQgAJhBQPqBWNnf66ob9luV7I9X5t6zvWH/oOfYoCfNoKYQojBCCNn9oadqe7P1qowkjc0QZcqgKSrPqht9jBC26pQlKfqxxwQl3D7sN9N0xODjF6KM5hFs2vHvihAWpX+eGnCFBAVNPX1F+fr808v5jDO3h7Aovd044AlLl6WbyqzaP9T0vNY48ND6IpP6c+lnacqsVSTrlM6wiBBKVnMc/fnGQsUxVr1KafcijBFC6QaVimN0ShYhxFGUSc0xZ+4iOpYpsuqsOmX0GJGSZaw6JS/iyBlSdUpY8AMzDUg/ECvPH+1GCG3INm/KMS82a445fK+f7L+i0KZSsHdWZhzocbrC4t+Pd/+7ceDm4pT71uRnm9QURRGc+DR8WPzW1jqWQgghjJAvPIn0/+JA62NHOxBCGXr10e+sGX0+wAun+t0IIZ1asS7XOvGNQz7+xRY7S6GvlaclG1XP1Pf3eEPbGwevWZQxekyzN3j31roWb6jB6Vew9O1Ls8xqLiSe9i1/3O64/KWD1QNuhNHyZN31C9LP9kUO2r2lf9sduWtsveGii9JOOyT29Tq//urRarsHSbhAr7p1SSZDy/j/AYBpAMsLICYaBjyHhzw0QpUpepWSzbfqEELbOof7XQGE0JfKUl+4ckFVRpKWY5yB8FM13Te+XeMMhglOHIWCplQMo2IYFUMzk902KIqiMUVjapydBCMUliSEEKYpNJmcvt8wyPOCWcllGFQFemWWVokQerPNLkif+xk8vPhe58gJh0/J0D9fW/jdJZljDfGnPMHtncOekFBu0vz5CxUVKYazfQsKIRqhyDjHjqXNG/p3p6Pfx+frVX+4rKwqxyzr1ggA0wBW/cD0kSTpzcYBV0iQEPpVdccTh7t8YQEhNOANfdA+/M1FGSxDf7k87dJC27Y2+0OfNR51+Pb1Oj9pGLxmcSb5pygVzDNXLFiSrIsYfL73bu1eu3fcMT9YmPG9ZdkIIUV0WKeCodP1KtTv9vtCdb3Oyoyksa+6A+F/Ng8ihAZD4Ru31ikpyh0MI4QOdI80DnnLz4h4mkbxrcqMV072tbiDb57o/c6CdJXx8wtnVYap0qp7qa73pNP/Xqt9cbqRnvQmg9ACk+aZKyuS1AqEUJpJPfr8IpuhKsf84rGuVk/w5fq+jfkWtQLWZMDMAjMMmD4jQeH1xkEJIRPH5Km5FAWTr1UimgpJ+K0TvQFeeOlY99E+F8dQXy623bY4KxLcEhInsdicAyVFZSWp85J1ecm6XKtWzU7iAeUYWqNgNQqWZejgGIuQimNW5lpYGoUk/B+fNO5utbsD4SF3cH+H41DPSM2Au6bPhRDKUHHZSjZFwWRrFQihFndwZ/vw6ElSVdztizP/eGmpgqEP270/3dEYGPMRF5m1v72k5GulaQihJw62v11/Vtc0TSE1x0TGGeQ/P0OFSf3LtXl3LMtBCP2rcfCZo12TJjoAQByBVT8wfRqGPIcGPQih2xdlfm9JVuTJ/397w9utQ9t7nI5A+JWmwSM7mwotWoZhGgfdgoS1LL0ozTjViWXz7Ined9rsEXndsr54Q7Et8jxFUd8oT3umrq+2z/lZ18h1bx/PNWl4Qezz8nevyAn6w/aQwNHU019cUGrWIoQGfKFb36lt8QRfrO//3vLs0fPTFHVZke2GIts/TvW/Ut//1SLbxoLPPQdqBfuT1bkft9l7faGf7W3lJfTE0S6EkJcXH/ys6bkrKiKH1bsCN7xdE7n/rcww/eXKBaNnULDMfStz327orx/xP7q/7aoiW45ZG/f/JQAYBVb9wPR5rrYXYWxSsJuLbAXJusi/r5WlsDTlDYuv1/XaVFy3N/RZx/D21qEubyhTr/r9hpLS1PhLf4+fP2r3HrV7j9m97pAw9iWzVvHa1Qu/XpKKaKo/EN7f5zoy5B0KhlUIvd48iBBamaxfmWGKDH5ZhmlDngUhVDPkjviHR2EZ+kdrC/KNKp8o/XhXc8ewf+yrRRbdz1bkKGiqye59YGdTncOLEBIxrhn0jO5C/KJUO+yLjLPJFRz3FZI03ANr8vUs3efjH9nV7Iv+FgAQXygMW0tguvjCoiBJNKI0HDMalBIWpYAgYYSVDI0Q6nUGukcC/rCYqlfmWLQGFXe28BV3SIi8S3XGpMOLUkAQKURpz5wfY+wPiwLGHEVpFKyEsZcXMYqawxqW4SYUcuBFadATbOj39HqCOSZNUYrOrFGGRAkjzFG0mqNHPatBQQyJEoUoDUsLEg5JEkNRGo6hKUrC2B8WRYxpRKk5OhJrpKBpFUtTFOULhev7PGL0BcUxdHmqHlMUL0Xlp7EUrVUwHl6QMOZoWs3SFEUJkhQISxLCLEWpOYYGZy8wY4D0AwAAJBxg8AEAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhAOkHwAAIOEA6QcAAEg4QPoBAAASDpB+AACAhOP/AZ8nBiXtC0dgAAAAAElFTkSuQmCC";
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
