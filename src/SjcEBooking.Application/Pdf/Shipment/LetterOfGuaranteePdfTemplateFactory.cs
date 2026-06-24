// using Abp.Extensions;
// using SjcEBooking.Application.Pdf.Dto;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.IO;
// using System.Linq;

// namespace SjcEBooking.Application.Pdf.Shipment
// {
//     internal static class LetterOfGuaranteePdfTemplateFactory
//     {
//         public static LetterOfGuaranteePdfTemplateDto Build(
//             IRepositoryService repositoryService,
//             SHP_SHIPMENT shipment,
//             UserSessionInfoDto session, string contentRootPath)
//         {
//             //测试
//             //session.user_id = 1;
//             //session.branch_pk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";
//             //session.company_pk = "03325E9C-785C-49EE-9459-4F6A10C5FED6";

//             var company = repositoryService.SysCompanyRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == session.company_pk);
//             var branch = repositoryService.SysBranchRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == session.branch_pk);
//             var user = repositoryService.SysUserRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.Id == session.user_id);

//             var csl = repositoryService.CslConShipRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.csl_shipment == shipment.pk);

//             CON_CONSOL consol = null;
//             if (csl != null)
//             {
//                 consol = repositoryService.ConConsolRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.pk == csl.csl_consol);
//             }

//             if (consol == null && !shipment.shp_consol_reference.IsNullOrWhiteSpace())
//             {
//                 consol = repositoryService.ConConsolRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.pk == shipment.shp_consol_reference)
//                     ?? repositoryService.ConConsolRepository.GetAllReadonly()
//                         .FirstOrDefault(x => x.con_unique_consign_ref == shipment.shp_consol_reference);
//             }

//             var firstContainer = repositoryService.CtrContainerRepository.GetAllReadonly()
//                 .Where(x => x.ctr_shipment == shipment.pk && x.ctr_is_active == 1)
//                 .OrderBy(x => x.Id)
//                 .FirstOrDefault();

//             var addresses = repositoryService.AddJobAddressRepository.GetAllReadonly()
//                 .Where(x => x.add_parent_table_code == "SHP"
//                     && x.add_parent_id == shipment.pk
//                     && x.add_is_active == 1)
//                 .ToList();

//             var shipperAddress = addresses.FirstOrDefault(x => string.Equals(x.add_address_type, "SHIPPER", StringComparison.OrdinalIgnoreCase));
//             var consigneeAddress = addresses.FirstOrDefault(x => string.Equals(x.add_address_type, "CONSIGNEE", StringComparison.OrdinalIgnoreCase));

//             var docData = repositoryService.JobDocDataRepository.GetAllReadonly()
//                 .Where(x => x.parent_table == "SHP" && x.related_key == shipment.pk)
//                 .OrderByDescending(x => x.CreationTime)
//                 .ThenByDescending(x => x.Id)
//                 .FirstOrDefault();

//             var vesselName = consol?.con_vessel;
//             if (vesselName.IsNullOrWhiteSpace())
//             {
//                 vesselName = docData?.vessel_name;
//             }

//             string imoNo = string.Empty;
//             if (!vesselName.IsNullOrWhiteSpace())
//             {
//                 imoNo = repositoryService.VesselListRepository.GetAllReadonly()
//                     .Where(x => x.is_active == 1)
//                     .Where(x => x.vessel_name != null)
//                     .FirstOrDefault(x => x.vessel_name.ToLower() == vesselName.ToLower())?.lloyds_imo
//                     ?? string.Empty;
//             }

//             var shipperBlock = BuildAddressMultiLine(
//                 shipperAddress?.add_address_name,
//                 shipperAddress?.add_address1,
//                 shipperAddress?.add_address2,
//                 shipperAddress?.add_address3,
//                 shipperAddress?.add_city,
//                 shipperAddress?.add_state,
//                 shipperAddress?.add_country_code);
//             if (shipperBlock.IsNullOrWhiteSpace())
//             {
//                 shipperBlock = docData?.shipper_address_desc ?? string.Empty;
//             }

//             var consigneeBlock = BuildAddressMultiLine(
//                 consigneeAddress?.add_address_name,
//                 consigneeAddress?.add_address1,
//                 consigneeAddress?.add_address2,
//                 consigneeAddress?.add_address3,
//                 consigneeAddress?.add_city,
//                 consigneeAddress?.add_state,
//                 consigneeAddress?.add_country_code);
//             if (consigneeBlock.IsNullOrWhiteSpace())
//             {
//                 consigneeBlock = docData?.consignee_address_desc ?? string.Empty;
//             }

//             var recipientLines = "THE IMPORT MANAGER";
//             if (!consigneeBlock.IsNullOrWhiteSpace())
//             {
//                 recipientLines = $"{recipientLines}\n{consigneeBlock}";
//             }

//             var companyName = company?.name;
//             if (companyName.IsNullOrWhiteSpace())
//             {
//                 companyName = branch?.branch_name ?? string.Empty;
//             }

//             var consigneeName = consigneeAddress?.add_address_name;
//             if (consigneeName.IsNullOrWhiteSpace())
//             {
//                 consigneeName = FirstLineOrEmpty(docData?.consignee_address_desc);
//             }

//             var shipperName = shipperAddress?.add_address_name;
//             if (shipperName.IsNullOrWhiteSpace())
//             {
//                 shipperName = FirstLineOrEmpty(docData?.shipper_address_desc);
//             }

//             var pack = repositoryService.PacJobPackingRepository.GetAllReadonly()
//                 .Where(x => x.pac_shp == shipment.pk).ToList();
//             var containerRows = new List<LetterOfGuaranteeContainerRow>();

//             if (pack != null && pack.Any())
//             {
//                 foreach (var item in pack)
//                 {
//                     containerRows.Add(new LetterOfGuaranteeContainerRow
//                     {
//                         ContainerNo = item.pac_container_num ?? string.Empty,
//                         SealNo = item.pac_seal_num ?? string.Empty,
//                         TypeText = item.pac_container_type,
//                         WeightText = FormatMeasure(item.pac_gross_weight, item.pac_weight_unit),
//                         VolumeText = FormatMeasure(item.pac_actual_volume, item.pac_actual_volume_uom),
//                         PacksText = FormatInt(item.pac_package_count, item.pac_pack_type)
//                     });
//                 }
//             }

//             var logoBase64 = GetBranchLogoDataUri(repositoryService, session, contentRootPath);

//             var dto = new LetterOfGuaranteePdfTemplateDto
//             {
//                 CompanyLogoBase64 = logoBase64,
//                 CompanyName = companyName,
//                 CompanyAddressMultiLine = BuildAddressMultiLine(
//                     null,
//                     branch?.address1 ?? company?.address1,
//                     branch?.address2 ?? company?.address2,
//                     branch?.address3 ?? company?.address3,
//                     branch?.city ?? company?.city,
//                     branch?.state ?? company?.state,
//                     branch?.country_code ?? company?.country_code),
//                 CompanyAddress1 = branch?.address1 ?? company.address1,
//                 CompanyAddress2 = branch?.address2 ?? company.address2,
//                 CompanyPhone = branch?.phone ?? company?.phone ?? string.Empty,
//                 Title = "Arrival Letter of Guarantee",
//                 PageText = "Page 1 of 1",
//                 RecipientBlock = recipientLines,
//                 ShipmentNo = shipment.shp_consign_no ?? string.Empty,
//                 ConsolNo = consol?.con_unique_consign_ref ?? shipment.shp_consol_reference ?? string.Empty,
//                 PrintedDate = DateTime.Now.ToString("dd-MMM-yy HH:mm", CultureInfo.InvariantCulture),
//                 AvailableDate = FormatDateTime(firstContainer?.ctr_fcl_available, "dd-MMM-yy HH:mm"),
//                 PrintedBy = user?.full_name.IsNullOrWhiteSpace() == false
//                     ? user.full_name
//                     : user?.login_name ?? string.Empty,
//                 ConsignorBlock = shipperBlock,
//                 ConsigneeBlock = consigneeBlock,
//                 VesselVoyageImoText = BuildVesselVoyageImo(
//                     vesselName,
//                     consol?.con_voyage ?? docData?.voyage_number,
//                     imoNo),
//                 WeightText = FormatMeasure(shipment.shp_actual_weight, shipment.shp_unit_of_weight),
//                 VolumeText = FormatMeasure(shipment.shp_actual_volume, shipment.shp_unit_of_volume),
//                 ChargeableText = FormatMeasure(shipment.shp_actual_chargeable, shipment.shp_unit_of_volume),
//                 PortOfLoadingText = FormatPort(
//                     shipment.shp_load_port ?? docData?.port_of_loading,
//                     shipment.shp_load_port_name ?? docData?.port_of_loading_name),
//                 EtdText = FormatDateTime(shipment.shp_etd ?? consol?.con_etd ?? docData?.etd, "dd-MMM-yy"),
//                 PortOfDischargeText = FormatPort(
//                     shipment.shp_discharge_port ?? docData?.port_of_discharge,
//                     shipment.shp_discharge_port_name ?? docData?.port_of_discharge_name),
//                 EtaText = FormatDateTime(shipment.shp_eta ?? consol?.con_eta ?? docData?.eta, "dd-MMM-yy"),
//                 GoodsDescription = shipment.shp_goods_description ?? docData?.goods_description ?? string.Empty,
//                 OceanBillOfLading = consol?.con_master_bill_num ?? docData?.masterbill_number ?? string.Empty,
//                 HouseBillOfLading = shipment.shp_house_bill ?? docData?.housebill_number ?? string.Empty,
//                 MarksAndNumbers = shipment.shp_marks_nos ?? docData?.marks_nos ?? string.Empty,
//                 ContainerRow = containerRows,
//                 DeclarationTitle = "Guarantee Declaration",
//                 DeclarationIntro1 = $"The above goods were shipped on the above vessel by {FallbackName(shipperName)} (and consigned to us) but the relevant Bills of Lading have not yet arrived.",
//                 DeclarationIntro2 = $"We hereby request {FallbackName(companyName)} (you) to deliver such goods to {FallbackName(consigneeName)} (us) without production of the Bills of Lading.",
//                 SignatureLabel = "Signature:",
//                 SignatureDateLabel = "Date:",
//                 CompanyStampLabel = "Company Stamp and Authorised Signature:",
//                 AuthorisedSignatoryLabel = "Name of Authorised Signatory:"
//             };

//             dto.DeclarationClauses.Add("To indemnify you and hold you harmless in respect of any liability, loss or damage of whatsoever nature which you may sustain by reason of delivering the goods to us (the Consignee) in accordance with our request.");
//             dto.DeclarationClauses.Add("To pay you on demand the amount of any loss or damage which the master and/or agents of the vessel or any other of your servants or agents whatsoever may incur as a result of delivering the goods as aforesaid.");
//             dto.DeclarationClauses.Add("In the event of any proceedings being commenced against you or any of your servant or agents in connection with the delivery of the goods as aforesaid, to provide you or them from time to time on demand with sufficient to defend the same.");
//             dto.DeclarationClauses.Add("If called upon to do so at any time while the goods are in our custody, possession or control to redeliver the same to you.");
//             dto.DeclarationClauses.Add("To produce and deliver to you the Bills of Lading for the above goods duly endorsed, as soon as these documents shall have arrived.");
//             dto.DeclarationClauses.Add("Liability of each and every person under this indemnity shall be joint and several and shall not be conditional upon your proceeding first against any person, whether or not such person is party to or liable under this indemnity.");
//             dto.DeclarationClauses.Add("This indemnity shall be construed in accordance with Hong Kong law and each and every person liable under this indemnity shall at your request summit to the jurisdiction of the High Court of Hong Kong and the liability there under shall be determined accordingly.");

//             return dto;
//         }

//         private static string BuildContainerType(CTR_CONTAINER container, SHP_SHIPMENT shipment)
//         {
//             var type = container?.ctr_type ?? string.Empty;
//             var mode = shipment?.shp_packing_mode;
//             if (mode.IsNullOrWhiteSpace())
//             {
//                 mode = container?.ctr_container_mode;
//             }

//             if (mode.IsNullOrWhiteSpace())
//             {
//                 return type;
//             }

//             if (type.IsNullOrWhiteSpace())
//             {
//                 return mode;
//             }

//             return $"{type} {mode}";
//         }

//         private static string BuildVesselVoyageImo(string vessel, string voyage, string imo)
//         {
//             var vesselText = vessel ?? string.Empty;
//             var voyageText = voyage ?? string.Empty;
//             var imoText = imo ?? string.Empty;

//             if (vesselText.IsNullOrWhiteSpace() && voyageText.IsNullOrWhiteSpace() && imoText.IsNullOrWhiteSpace())
//             {
//                 return string.Empty;
//             }

//             return string.Join(" / ", new[] { vesselText, voyageText, imoText }.Where(x => !x.IsNullOrWhiteSpace()));
//         }

//         private static string BuildAddressMultiLine(
//             string name,
//             string address1,
//             string address2,
//             string address3,
//             string city,
//             string state,
//             string country)
//         {
//             var head = new[] { name, address1, address2, address3 }
//                 .Where(x => !x.IsNullOrWhiteSpace())
//                 .ToList();

//             var cityLine = string.Join(", ", new[] { city, state, country }.Where(x => !x.IsNullOrWhiteSpace()));
//             if (!cityLine.IsNullOrWhiteSpace())
//             {
//                 head.Add(cityLine);
//             }

//             return string.Join("\n", head);
//         }

//         private static string FormatPort(string code, string name)
//         {
//             if (code.IsNullOrWhiteSpace() && name.IsNullOrWhiteSpace())
//             {
//                 return string.Empty;
//             }

//             if (name.IsNullOrWhiteSpace())
//             {
//                 return code ?? string.Empty;
//             }

//             if (code.IsNullOrWhiteSpace())
//             {
//                 return name;
//             }

//             return $"{code} = {name}";
//         }

//         private static string FormatDateTime(string raw, string format)
//         {
//             if (raw.IsNullOrWhiteSpace())
//             {
//                 return string.Empty;
//             }

//             if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value)
//                 || DateTime.TryParse(raw, out value))
//             {
//                 return value.ToString(format, CultureInfo.InvariantCulture);
//             }

//             return raw;
//         }

//         private static string FormatMeasure(decimal? value, string uom)
//         {
//             if (!value.HasValue)
//             {
//                 return string.Empty;
//             }

//             var text = value.Value.ToString("0.###", CultureInfo.InvariantCulture);
//             return uom.IsNullOrWhiteSpace() ? text : $"{text} {uom}";
//         }

//         private static string FormatInt(int? value, string unit)
//         {
//             if (!value.HasValue)
//             {
//                 return string.Empty;
//             }

//             return unit.IsNullOrWhiteSpace() ? value.Value.ToString(CultureInfo.InvariantCulture) : $"{value.Value.ToString(CultureInfo.InvariantCulture)} {unit}";
//         }

//         private static string FirstLineOrEmpty(string value)
//         {
//             if (value.IsNullOrWhiteSpace())
//             {
//                 return string.Empty;
//             }

//             return value.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)[0];
//         }

//         private static string FallbackName(string value)
//         {
//             return value.IsNullOrWhiteSpace() ? "" : value;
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
//                 logoFileName = "PDF_SHP_000003.png";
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
//     }
// }
