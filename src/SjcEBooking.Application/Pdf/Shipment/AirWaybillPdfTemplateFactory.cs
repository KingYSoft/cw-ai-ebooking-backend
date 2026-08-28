// using SjcEBooking.Application.Pdf.Dto;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.Linq;
// using System.Text;

// namespace SjcEBooking.Application.Pdf.Shipment
// {
//     internal static class AirWaybillPdfTemplateFactory
//     {
//         public static AirWaybillPdfTemplateDto Build(
//             IRepositoryService repositoryService,
//             SHP_SHIPMENT shipment,
//             UserSessionInfoDto session)
//         {
//             var docData = repositoryService.JobDocDataRepository.GetAllReadonly()
//                 .Where(x => x.parent_table == "SHP" && x.related_key == shipment.pk)
//                 .OrderByDescending(x => x.CreationTime)
//                 .ThenByDescending(x => x.Id)
//                 .FirstOrDefault();

//             var routings = repositoryService.RoutingRepository.GetAllReadonly()
//                 .Where(x => x.routing_parent_type == "SHP"
//                          && x.routing_parent_pk == shipment.pk
//                          && x.routing_is_active == 1)
//                 .OrderBy(x => x.routing_leg_order)
//                 .ToList();

//             var job = repositoryService.JobJobRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.job_parent_table_code == "SHP"
//                                   && x.job_parent_id == shipment.pk
//                                   && x.job_is_active == 1);

//             var charges = job == null
//                 ? new List<JCH_JOB_CHARGE>()
//                 : repositoryService.JchJobChargeRepository.GetAllReadonly()
//                     .Where(x => x.jch_job == job.pk)
//                     .OrderBy(x => x.jch_sort_num)
//                     .ThenBy(x => x.jch_display_sequence)
//                     .ToList();

//             var consol = ResolveConsol(repositoryService, shipment.pk);
//             var jobMawb = consol == null
//                 ? null
//                 : repositoryService.JobMawbRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.mwb_con_pk == consol.pk && x.is_active == 1);

//             return BuildFromEntities(shipment, docData, routings, charges, session, consol, jobMawb);
//         }

//         internal static AirWaybillPdfTemplateDto BuildFromEntities(
//             SHP_SHIPMENT shipment,
//             JOB_DOC_DATA docData,
//             IReadOnlyList<ROUTING> routings,
//             IReadOnlyList<JCH_JOB_CHARGE> charges,
//             UserSessionInfoDto session,
//             CON_CONSOL consol = null,
//             JOB_MAWB jobMawb = null)
//         {
//             var firstRouting = routings?.OrderBy(x => x.routing_leg_order).FirstOrDefault();
//             var secondRouting = routings?.OrderBy(x => x.routing_leg_order).Skip(1).FirstOrDefault();
//             var masterBill = FirstNonEmpty(
//                 docData?.masterbill_number,
//                 consol?.con_master_bill_num,
//                 FormatMawb(jobMawb));
//             var hawb = FirstNonEmpty(docData?.housebill_number, shipment.shp_house_bill, shipment.shp_consign_no);
//             var currency = FirstNonEmpty(
//                 docData?.cargo_value_currency,
//                 shipment.shp_goods_value_currency,
//                 shipment.shp_insurance_currency,
//                 session?.home_currency,
//                 "AUD");
//             var chargesCode = FirstNonEmpty(docData?.freight_terms, shipment.shp_freight_terms);
//             var wtValCode = GetChargeCodePart(chargesCode, 0);
//             var otherCode = GetChargeCodePart(chargesCode, 1);
//             var collect = chargesCode?.StartsWith("C", StringComparison.OrdinalIgnoreCase) == true;
//             var mawbCode = FormatMAWBCode(masterBill);
//             var awbParts = FormatAwbParts(masterBill, docData?.origin_code);
//             var awbCode = FormatAwbCode(masterBill, docData?.origin_code);
//             var isAgreed = string.Equals(docData?.is_agreed, "Y", StringComparison.OrdinalIgnoreCase);
//             var shipperAddress = docData?.shipper_address_desc ?? string.Empty;
//             var consigneeAddress = docData?.consignee_address_desc ?? string.Empty;

//             var dto = new AirWaybillPdfTemplateDto
//             {
//                 LogoDataUri = BuildLogoDataUri(),
//                 MawbCode = mawbCode,
//                 AwbCode = awbCode,
//                 AwbPrefix = awbParts.Prefix,
//                 AwbAirportCode = awbParts.AirportCode,
//                 AwbSerialNumber = awbParts.SerialNumber,
//                 AwbFooterNumber = FormatAwbFooter(masterBill),
//                 HawbNo = string.IsNullOrWhiteSpace(hawb) ? string.Empty : $"HAWB No: {hawb}",
//                 ShipperDesc = shipperAddress,
//                 ShipperAddress = shipperAddress,
//                 ShipperAccountNumber = docData?.shipper_code ?? string.Empty,
//                 ConsigneeDesc = consigneeAddress,
//                 ConsigneeAddress = consigneeAddress,
//                 ConsigneeAccountNumber = docData?.consignee_code ?? string.Empty,
//                 IssuingCarrierNameCity = FirstNonEmpty(session?.branch_name, session?.company_name),
//                 AccountingInformation = BuildAccountingInformation(docData),


//                 IataCode = docData?.iata_code ?? string.Empty,
//                 DepartureAirport = FirstNonEmpty(docData?.origin_name, shipment.shp_origin_name, shipment.shp_origin),
//                 ReferenceNumber = FirstNonEmpty(docData?.account_no, docData?.ref_no, shipment.shp_booking_reference),
//                 OptionalShippingInformation = FormatTerms(FirstNonEmpty(docData?.inco_terms, shipment.shp_inco)),
//                 RoutingTo1 = FirstNonEmpty(firstRouting?.routing_discharge_port, firstRouting?.routing_load_port),
//                 RoutingByFirstCarrier = FirstNonEmpty(firstRouting?.routing_carrier, consol?.con_carrier, shipment.shp_preferred_carrier),

//                 RoutingTo2 = FirstNonEmpty(secondRouting?.routing_discharge_port, docData?.destination_code, shipment.shp_destination),
//                 RoutingBy2 = secondRouting?.routing_carrier ?? string.Empty,

//                 Currency = currency,
//                 ChargesCode = chargesCode ?? string.Empty,
//                 WtValPrepaidMark = wtValCode == "P" ? "X" : string.Empty,
//                 WtValCollectMark = wtValCode == "C" ? "X" : string.Empty,
//                 OtherPrepaidMark = otherCode == "P" ? "X" : string.Empty,
//                 OtherCollectMark = otherCode == "C" ? "X" : string.Empty,

//                 DeclaredValueCarriage = FirstNonEmpty(docData?.dv_carriage, "NVD"),
//                 DeclaredValueCustoms = FirstNonEmpty(docData?.dv_customs, "NCV"),

//                 DestinationAirport = FirstNonEmpty(docData?.destination_name, shipment.shp_destination_name, shipment.shp_destination),
//                 RequestedFlightDate1 = FormatFlightDate(firstRouting),
//                 RequestedFlightDate2 = FormatFlightDate(secondRouting),
//                 CargoInsuranceAmount = FormatMoney(shipment.shp_insurance_value, shipment.shp_insurance_currency),
//                 HandlingInformation = FirstNonEmpty(docData?.remarks, "PLEASE NOTIFY CONSIGNEE ON ARRIVAL."),
//                 ImpCode = docData?.ref_no ?? string.Empty,
//                 SciCode = FirstNonEmpty(docData?.sci, "SCI"),
//                 Pieces = FirstNonEmpty(FormatInt(shipment.shp_total_package_count), FormatInt(shipment.shp_outer_packs)),
//                 GrossWeight = FormatDecimal(shipment.shp_actual_weight, "0.0"),
//                 WeightUnit = FormatWeightUnit(shipment.shp_unit_of_weight),
//                 RateClass = "Q",
//                 Commodity = shipment.shp_commodity,
//                 ChargeableWeight = FormatDecimal(shipment.shp_actual_chargeable, "0.0"),
//                 TotalAmount = "As Agreed",
//                 GoodsDescription = NormalizeGoodsDescription(FirstNonEmpty(docData?.goods_description, shipment.shp_goods_description)),
//                 TotalOtherDueAgent = "As Agreed",
//                 ShipperSignatureName = session?.full_name ?? string.Empty,
//                 TotalPrepaid = collect ? string.Empty : "As Agreed",
//                 TotalCollect = collect ? "As Agreed" : string.Empty,
//                 ExecutedDate = FormatDate(FirstNonEmpty(docData?.issue_date, shipment.shp_shipped_on_board_date), "dd-MMM-yy"),
//                 ExecutedPlace = FirstNonEmpty(docData?.place_of_issue_name, docData?.place_of_issue, session?.branch_name),
//                 IssuingCarrierAgent = FirstNonEmpty(session?.company_name, session?.branch_name),
//                 OtherCharges = BuildOtherCharges(charges, isAgreed)
//             };

//             dto.Pieces = dto.Pieces ?? string.Empty;
//             dto.PageCount = 2 * (docData.number_of_original ?? 1);
//             return dto;
//         }

//         private static CON_CONSOL ResolveConsol(IRepositoryService repositoryService, string shipmentPk)
//         {
//             var link = repositoryService.CslConShipRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.csl_shipment == shipmentPk);
//             if (link == null)
//             {
//                 return null;
//             }

//             return repositoryService.ConConsolRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == link.csl_consol);
//         }

//         private static List<AirWaybillOtherChargeRow> BuildOtherCharges(IReadOnlyList<JCH_JOB_CHARGE> charges, bool isAgreed)
//         {
//             var rows = new List<AirWaybillOtherChargeRow>();
//             if (charges == null)
//             {
//                 return rows;
//             }

//             foreach (var charge in charges)
//             {
//                 var amount = charge.jch_ts_sell_amt ?? charge.jch_sell_home_invoice_amount;
//                 if (string.IsNullOrWhiteSpace(charge.jch_charge_desc) && !amount.HasValue)
//                 {
//                     continue;
//                 }

//                 var description = FirstNonEmpty(charge.jch_charge_desc, charge.jch_charge_code);
//                 var chargeType = FirstNonEmpty(charge.jch_charge_type, "A");
//                 rows.Add(new AirWaybillOtherChargeRow
//                 {
//                     Description = string.IsNullOrWhiteSpace(description) ? chargeType : $"{chargeType} {description}",
//                     Amount = isAgreed
//                         ? "AS AGREED"
//                         : amount.HasValue
//                         ? $"{FirstNonEmpty(charge.jch_sell_currency, charge.jch_sell_invoice_currency)} {amount.Value.ToString("0.00", CultureInfo.InvariantCulture)}".Trim()
//                         : string.Empty
//                 });
//             }

//             return rows;
//         }

//         private static string BuildAccountingInformation(JOB_DOC_DATA docData)
//         {
//             var alsoNotify = FirstNonEmpty(docData?.np1_address_desc, docData?.np2_address_desc);
//             return string.IsNullOrWhiteSpace(alsoNotify) ? string.Empty : $"ALSO NOTIFY: {alsoNotify}";
//         }

//         private static string BuildPartyAddress(
//             string addressDesc,
//             string name,
//             params string[] addressParts)
//         {
//             if (!string.IsNullOrWhiteSpace(addressDesc))
//             {
//                 return addressDesc;
//             }

//             var lines = new List<string>();
//             if (!string.IsNullOrWhiteSpace(name))
//             {
//                 lines.Add(name);
//             }

//             lines.AddRange(addressParts.Where(x => !string.IsNullOrWhiteSpace(x)));
//             return string.Join("\n", lines);
//         }

//         private static string FormatMAWBCode(string value)
//         {
//             if (string.IsNullOrWhiteSpace(value))
//             {
//                 return value;
//             }
//             return value.Length >= 0 ? value.Substring(0, 3) + "-" + value.Substring(3) : value;
//         }
//         private static string FormatAwbCode(string value, string airportCode)
//         {
//             var parts = FormatAwbParts(value, airportCode);
//             if (!string.IsNullOrWhiteSpace(parts.Prefix) && !string.IsNullOrWhiteSpace(parts.SerialNumber))
//             {
//                 return $"{parts.Prefix} {parts.AirportCode} {parts.SerialNumber}".Trim();
//             }

//             return value ?? string.Empty;
//         }

//         private static (string Prefix, string AirportCode, string SerialNumber) FormatAwbParts(string value, string airportCode)
//         {
//             var digits = DigitsOnly(value);
//             if (digits.Length >= 11)
//             {
//                 return (digits.Substring(0, 3), FirstNonEmpty(airportCode, "IAH"), digits.Substring(3));
//             }

//             return (value ?? string.Empty, FirstNonEmpty(airportCode, "IAH"), string.Empty);
//         }

//         private static string FormatAwbFooter(string value)
//         {
//             var digits = DigitsOnly(value);
//             if (digits.Length >= 11)
//             {
//                 return $"{digits.Substring(0, 3)}-{digits.Substring(3)}";
//             }

//             return value ?? string.Empty;
//         }

//         private static string FormatMawb(JOB_MAWB jobMawb)
//         {
//             if (jobMawb == null)
//             {
//                 return string.Empty;
//             }

//             return $"{jobMawb.mwb_prefix}{jobMawb.mwb_number}";
//         }

//         private static string FormatTerms(string value)
//         {
//             return string.IsNullOrWhiteSpace(value) ? string.Empty : $"TERMS: {value}";
//         }

//         private static string FormatFlightDate(ROUTING routing)
//         {
//             if (routing == null)
//             {
//                 return string.Empty;
//             }

//             var flight = routing.routing_voyage_flight ?? string.Empty;
//             var day = FormatDate(routing.routing_etd, "dd");
//             return string.IsNullOrWhiteSpace(day) ? flight : $"{flight}/{day}";
//         }

//         private static string FormatDate(string value, string format)
//         {
//             if (string.IsNullOrWhiteSpace(value))
//             {
//                 return string.Empty;
//             }

//             if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)
//                 || DateTime.TryParse(value, out dt))
//             {
//                 return dt.ToString(format, CultureInfo.InvariantCulture);
//             }

//             return value;
//         }

//         private static string FormatMoney(decimal? amount, string currency)
//         {
//             if (!amount.HasValue)
//             {
//                 return string.Empty;
//             }

//             var amountText = amount.Value % 1 == 0
//                 ? amount.Value.ToString("0", CultureInfo.InvariantCulture)
//                 : amount.Value.ToString("0.##", CultureInfo.InvariantCulture);
//             return $"{currency} {amountText}".Trim();
//         }

//         private static string FormatDecimal(decimal? value, string format)
//         {
//             return value.HasValue ? value.Value.ToString(format, CultureInfo.InvariantCulture) : string.Empty;
//         }

//         private static string FormatInt(int? value)
//         {
//             return value.HasValue ? value.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
//         }

//         private static string FormatWeightUnit(string value)
//         {
//             if (string.IsNullOrWhiteSpace(value))
//             {
//                 return string.Empty;
//             }

//             return value.Trim().StartsWith("K", StringComparison.OrdinalIgnoreCase) ? "K" : value.Trim().Substring(0, 1).ToUpperInvariant();
//         }

//         private static string GetChargeCodePart(string value, int index)
//         {
//             if (string.IsNullOrWhiteSpace(value) || value.Length <= index)
//             {
//                 return string.Empty;
//             }

//             return value.Trim().Substring(index, 1).ToUpperInvariant();
//         }

//         private static string NormalizeGoodsDescription(string value)
//         {
//             if (string.IsNullOrWhiteSpace(value) || value.Contains("\n"))
//             {
//                 return value ?? string.Empty;
//             }

//             return value
//                 .Replace(" N/M ", "\nN/M\n", StringComparison.OrdinalIgnoreCase)
//                 .Replace(" VOL ", "\nVOL ", StringComparison.OrdinalIgnoreCase);
//         }

//         private static string DigitsOnly(string value)
//         {
//             if (string.IsNullOrWhiteSpace(value))
//             {
//                 return string.Empty;
//             }

//             var sb = new StringBuilder();
//             foreach (var ch in value)
//             {
//                 if (char.IsDigit(ch))
//                 {
//                     sb.Append(ch);
//                 }
//             }

//             return sb.ToString();
//         }

//         private static string FirstNonEmpty(params string[] values)
//         {
//             return values?.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? string.Empty;
//         }

//         private static string BuildLogoDataUri()
//         {
//             return "data:image/png;base64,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";
//         }
//     }
// }
