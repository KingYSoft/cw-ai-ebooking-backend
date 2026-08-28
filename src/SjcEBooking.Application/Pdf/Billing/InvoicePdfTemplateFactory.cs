// using Abp.Collections.Extensions;
// using Abp.Timing;
// using Facade;
// using Microsoft.AspNetCore.Hosting;
// using Microsoft.CodeAnalysis.CSharp.Syntax;
// using Microsoft.Extensions.DependencyModel;
// using SjcEBooking.Application.Pdf.Dto;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Linq;
// using System.Reflection.PortableExecutable;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Pdf.Billing
// {
//     internal static class InvoicePdfTemplateFactory
//     {
//         public static InvoicePdfTemplateDto Build(
//             IRepositoryService repositoryService,
//             TTL_TEMP_LINES tempLine,
//             List<TTL_TEMP_LINES> allLinesForInvoice,
//             JOB_JOB job,
//             SHP_SHIPMENT shipment,
//             UserSessionInfoDto session, string contentRootPath)
//         {
//             // Billing party address
//             //var billingPartyAddress = BuildBillingPartyAddress(repositoryService, tempLine.ttl_billing_party);
//             var billingPartyInfo = BuildBillingPartyInfo(repositoryService, tempLine.ttl_billing_party);
//             var billingPartyCompanyName = billingPartyInfo.CompanyName;
//             var billingPartyAddress = billingPartyInfo.Address;

//             // Containers
//             var containers = repositoryService.CtrContainerRepository.GetAllReadonly()
//                 .Where(x => x.ctr_shipment == shipment.pk && x.ctr_is_active == 1)
//                 .ToList();
//             // Containers
//             var pacJonPacking = repositoryService.PacJobPackingRepository.GetAllReadonly()
//                 .Where(x => x.pac_shp == shipment.pk && x.pac_is_active == 1)
//                 .ToList();
//             // Company & Bank
//             var company = repositoryService.SysCompanyRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == session.company_pk);

//             //session.company_pk = "010B9E60-56FB-463F-91C3-594DBF876832";

//             var bank = repositoryService.BankRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.company == session.company_pk && x.is_active == 1
//                     && x.currency == tempLine.ttl_ts_currency);

//             // fallback: any active bank for this company
//             bank ??= repositoryService.BankRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.company == session.company_pk && x.is_active == 1);

//             // Shipper / Consignee from SHP_SHIPMENT related doc data or booking party
//             var docData = repositoryService.JobDocDataRepository.GetAllReadonly()
//                 .Where(x => x.parent_table == "SHP" && x.related_key == shipment.pk)
//                 .OrderByDescending(x => x.CreationTime)
//                 .ThenByDescending(x => x.Id)
//                 .FirstOrDefault();

//             var OriginInfo = repositoryService.RlPortCodeRepository.GetAllReadonly()
//                 .Where(x => x.rl_code == shipment.shp_origin).FirstOrDefault();

//             var DestinationInfo = repositoryService.RlPortCodeRepository.GetAllReadonly()
//                 .Where(x => x.rl_code == shipment.shp_destination).FirstOrDefault();

//             // Shipper / Consignee: prefer docData, fallback to add_job_address
//             var shipperName = docData?.shipper_name;
//             var consigneeName = docData?.consignee_name;
//             if (string.IsNullOrWhiteSpace(shipperName) || string.IsNullOrWhiteSpace(consigneeName))
//             {
//                 var addresses = repositoryService.AddJobAddressRepository.GetAllReadonly()
//                     .Where(x => x.add_parent_id == shipment.pk
//                                 && x.add_parent_table_code == "SHP"
//                                 && x.add_is_active == 1)
//                     .ToList();
//                 if (string.IsNullOrWhiteSpace(shipperName))
//                     shipperName = addresses.FirstOrDefault(x => x.add_address_type == "SHIPPER")?.add_address_name;
//                 if (string.IsNullOrWhiteSpace(consigneeName))
//                     consigneeName = addresses.FirstOrDefault(x => x.add_address_type == "CONSIGNEE")?.add_address_name;
//             }

//             // Resolve job numbers for all lines
//             var jobPks = allLinesForInvoice.Select(x => x.ttl_job).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
//             var jobMap = repositoryService.JobJobRepository.GetAllReadonly()
//                 .Where(x => jobPks.Contains(x.pk))
//                 .ToDictionary(x => x.pk, x => x.job_job_num ?? string.Empty);

//             // 批量查出所有关联的 JCH_JOB_CHARGE
//             var chargePks = allLinesForInvoice
//                 .Select(x => x.job_charge_pk)
//                 .Where(x => !string.IsNullOrWhiteSpace(x))
//                 .Distinct().ToList();

//             // 批量查出所有关联的 JCH_JOB_CHARGE
//             var tthPks = allLinesForInvoice
//     .Select(x => x.ttl_tth)
//     .Where(x => !string.IsNullOrWhiteSpace(x))
//     .Distinct()
//     .ToList();

//             string dueDate = string.Empty;

//             if (tthPks.Any())
//             {
//                 var dueDateValue = repositoryService.TthTransactionHeaderRepository
//                     .GetAllReadonly()
//                     .Where(x => tthPks.Contains(x.pk))
//                     .Select(x => x.tth_due_date)
//                     .Where(x => !string.IsNullOrWhiteSpace(x))
//                     .Distinct()
//                     .FirstOrDefault();

//                 dueDate = dueDateValue ?? string.Empty;
//             }

//             var chargeMap = repositoryService.JchJobChargeRepository.GetAllReadonly()
//                 .Where(x => chargePks.Contains(x.pk))
//                 .GroupBy(x => x.pk)
//                 .ToDictionary(g => g.Key, g => g.First());

//             // Build charge lines
//             var chargeLines = new List<InvoiceChargeLineDto>();
//             decimal subTotal = 0;
//             decimal vatTotal = 0;
//             decimal homeTotal = 0;
//             decimal invoiceAmountTotal = 0;

//             foreach (var line in allLinesForInvoice.OrderBy(x => x.ttl_sequence))
//             {
//                 var amount = line.ttl_ts_amount ?? 0m;
//                 subTotal += amount;
//                 vatTotal += line.ttl_gstvat ?? 0m;
//                 homeTotal += line.ttl_home_amount ?? 0m;
//                 invoiceAmountTotal += line.ttl_home_invoice_amount ?? 0m;

//                 var jobNo = string.Empty;
//                 if (!string.IsNullOrWhiteSpace(line.ttl_job) && jobMap.ContainsKey(line.ttl_job))
//                     jobNo = jobMap[line.ttl_job];

//                 // Determine the unit format
//                 string qtyFormatted = line.ttl_unit_qty.HasValue
//                     ? (line.ttl_unit == "CBM" || line.ttl_unit == "KG"
//                         ? line.ttl_unit_qty.Value.ToString("F2")  // 3 decimal places for CBM and KG
//                         : line.ttl_unit_qty.Value.ToString("F0"))  // No decimal places for other units
//                     : string.Empty;  // In case ttl_unit_qty is null, just use an empty string

//                 // 取关联的 JCH_JOB_CHARGE，根据 AP/AR 决定 charge 币种
//                 var chargeCurrency = string.Empty;
//                 if (!string.IsNullOrWhiteSpace(line.job_charge_pk)
//                     && chargeMap.TryGetValue(line.job_charge_pk, out var jch))
//                 {
//                     chargeCurrency = line.ttl_line_type == "AP"
//                         ? jch.jch_cost_currency
//                         : jch.jch_sell_currency;
//                 }

//                 chargeLines.Add(new InvoiceChargeLineDto
//                 {
//                     ChargeCode = line.ttl_charge_code ?? string.Empty,
//                     Description = line.ttl_desc,
//                     LineType = line.ttl_line_type ?? string.Empty,
//                     JobNo = jobNo,
//                     UnitPrice = FormatCurrency(line.ttl_ts_currency, line.ttl_unit_price ?? 0m),
//                     TtlTsCurrency = line.ttl_ts_currency,
//                     TtlUnitPrice = (line.ttl_unit_price ?? 0m).ToString("F2"),
//                     Qty = qtyFormatted,
//                     Unit = line.ttl_unit ?? string.Empty,
//                     Amount = FormatCurrency(line.ttl_ts_currency, line.ttl_ts_amount ?? 0m),
//                     TtlTsAmount = (line.ttl_ts_amount ?? 0m).ToString("F2"),
//                     ChargeCurrency = chargeCurrency ?? string.Empty,
//                     InvoiceExchangeRate = line.ttl_invoice_exchange.HasValue
//                         ? line.ttl_invoice_exchange.Value.ToString("0.######")
//                         : string.Empty,
//                     InvoiceCurrency = line.ttl_invoice_currency ?? string.Empty,
//                     InvoiceAmount = line.ttl_home_invoice_amount.HasValue
//                         ? line.ttl_home_invoice_amount.Value.ToString("#,##0.000")
//                         : string.Empty,
//                 });
//             }

//             var total = subTotal + vatTotal;
//             var currency = tempLine.ttl_ts_currency ?? string.Empty;
//             var invoiceCurrency = allLinesForInvoice.First().ttl_invoice_currency ?? string.Empty;

//             // Container count
//             var containerCount = containers.Count > 0 ? containers.Count.ToString() : string.Empty;
//             //如果Container没有查到数据就从PacJobPacking里面捞
//             if (string.IsNullOrEmpty(containerCount))
//             {
//                 containerCount = pacJonPacking.Count > 0 ? pacJonPacking.Count.ToString() : string.Empty;
//             }

//             // Container / Seal numbers
//             var containerSealNos = BuildContainerSealNos(containers);

//             //如果Container没有查到数据就从PacJobPacking里面捞
//             if (string.IsNullOrEmpty(containerSealNos))
//             {
//                containerSealNos = BuildPacJobPacingSealNos(pacJonPacking);
//             }



//             // Vessel/Voyage
//             //var vesselVoyage = docData != null
//             //    ? $"{docData.vessel_name} / {docData.voyage_number}".Trim().TrimEnd('/')
//             //    : string.Empty;

//             var homeCurrency = tempLine.ttl_home_currency ?? string.Empty;
//             var exchangeRate = tempLine.ttl_exchange_rate;

//             string title = string.Empty;
//             string watermark = string.Empty;

//             var IsDraft = string.IsNullOrWhiteSpace(tempLine.ttl_post_date);

//             //获取当前账单类型

//             var mode = allLinesForInvoice.Select(a => a.ttl_line_type).FirstOrDefault();
//             if (IsDraft)
//             {
//                 //如果是草稿
//                 if (mode.Equals("AP"))
//                 {
//                     title = "Supplier Invoice";
//                 }
//                 if (mode.Equals("AR"))
//                 {
//                     title = "Proforma Invoice";
//                 }
//                 //title = "Proforma Invoice";
//                 watermark = "DRAFT";
//             }
//             else
//             {
//                 //如果不是草稿
//                 title = "Invoice";
//                 watermark = "";
//             }

//             var consol = repositoryService.ConConsolRepository.GetAllReadonly()
//             .Where(x => x.con_is_cancelled == 0 && repositoryService.CslConShipRepository.GetAllReadonly()
//             .Any(s => s.csl_consol == x.pk && repositoryService.ShpShipmentRepository.GetAllReadonly()
//             .Any(t => t.pk == shipment.pk && t.pk == s.csl_shipment)))
//             .OrderByDescending(x => x.CreationTime)
//             .ThenByDescending(x => x.Id)
//             .FirstOrDefault();

//             var vesselVoyage = consol != null
//               ? $"{consol.con_vessel} / {consol.con_voyage}".Trim().TrimEnd('/')
//               : string.Empty;

//             //branch
//             string branchPk = string.Empty;
//             string branchCode = string.Empty;
//             string companyCode = string.Empty;

//             if (!string.IsNullOrEmpty(session.branch_pk))
//             { branchPk = session.branch_pk; }
//             if (!string.IsNullOrEmpty(session.branch_code))
//             { branchCode = session.branch_code; }
//             if (!string.IsNullOrEmpty(session.company_code))
//             { companyCode = session.company_code; }

//             if (string.IsNullOrEmpty(branchPk) && string.IsNullOrEmpty(branchCode) && string.IsNullOrEmpty(companyCode))
//                 throw new AppException(("UserBranchNotFound"));

//             var branch = repositoryService.SysBranchRepository.GetAllReadonly()
//                 .WhereIf(!string.IsNullOrWhiteSpace(branchPk), x => x.pk == branchPk)
//                .WhereIf(!string.IsNullOrWhiteSpace(branchCode), x => x.code == branchCode)
//                .WhereIf(!string.IsNullOrWhiteSpace(companyCode), x => x.code == branchCode)
//                 .FirstOrDefault();

//             //获取con_unique_consign_ref consol no

//             var cslConShipInfo = repositoryService.CslConShipRepository.GetAllReadonly().FirstOrDefault(x => x.csl_shipment == shipment.pk);

//             var consoleInfo = cslConShipInfo == null
//                 ? null
//                 : repositoryService.ConConsolRepository.GetAllReadonly().FirstOrDefault(x => x.pk == cslConShipInfo.csl_consol);

//             var logoBase64 = GetBranchLogoDataUri(repositoryService, session, contentRootPath);

//             return new InvoicePdfTemplateDto
//             {
//                 LogoBase64 = logoBase64,
//                 CompanyName = branch.branch_name,
//                 CompanyAddress1 = branch?.address1 ?? company.address1,
//                 CompanyAddress2 = branch?.address2 ?? company.address2,
//                 CompanyPhone = branch?.phone ?? company?.phone ?? string.Empty,
//                 Title = title,
//                 Watermark = watermark,
//                 //CompanyName = company?.name ?? "SJC GLOBAL FREIGHT LTD",
//                 LogoDataUri = BuildLogoDataUri(),
//                 BillingPartyCompanyName = billingPartyCompanyName,
//                 BillingPartyAddress = billingPartyAddress,
//                 InvoiceNo = tempLine.ttl_temp_number,
//                 //InvoiceDate = Abp.Timing.Clock.Now.ToString("dd/MM/yyyy"),
//                 InvoiceDate = shipment.shp_etd ?? string.Empty,
//                 ShipperName = shipperName ?? string.Empty,
//                 ConsigneeName = consigneeName ?? string.Empty,
//                 ShipmentNo = shipment.shp_consign_no,
//                 Terms = docData?.freight_terms ?? shipment.shp_freight_terms ?? string.Empty,
//                 VesselVoyage = vesselVoyage ?? string.Empty,
//                 ContainerCount = containerCount,
//                 //MblNo = docData?.masterbill_number ?? string.Empty,
//                 MblNo = consol?.con_master_bill_num ?? string.Empty,
//                 HblNo = docData?.housebill_number ?? shipment.shp_house_bill ?? string.Empty,
//                 ContainerSealNos = containerSealNos,
//                 GrossWeight = FormatDecimal(shipment.shp_actual_weight, shipment.shp_unit_of_weight),
//                 Cbm = FormatDecimal(shipment.shp_actual_volume, shipment.shp_unit_of_volume),
//                 Etd = shipment.shp_etd ?? string.Empty,
//                 Eta = shipment.shp_eta ?? string.Empty,
//                 Origin = string.IsNullOrEmpty(shipment.shp_origin_name) ? (OriginInfo == null || string.IsNullOrEmpty(OriginInfo.rl_port_name)
//                          ? shipment.shp_origin : OriginInfo.rl_port_name) : shipment.shp_origin_name,
//                 //Destination = string.IsNullOrEmpty(shipment.shp_destination_name) ? OriginInfo.rl_port_name : shipment.shp_destination_name,
//                 Destination = string.IsNullOrEmpty(shipment.shp_destination_name) ? (DestinationInfo == null || string.IsNullOrEmpty(DestinationInfo.rl_port_name)
//                                ? shipment.shp_destination : DestinationInfo.rl_port_name) : shipment.shp_destination_name,
//                 //DueDate = shipment.shp_delivery_due_date ?? string.Empty,
//                 DueDate = DateTime.TryParse(dueDate, out var parsedDueDate)
//     ? parsedDueDate.ToString("yyyy-MM-dd")
//     : DateTime.TryParse(shipment.shp_delivery_due_date, out var parsedShipmentDueDate)
//         ? parsedShipmentDueDate.ToString("yyyy-MM-dd")
//         : string.Empty,
//                 IssuedDate = Abp.Timing.Clock.Now.ToString("dd/MM/yyyy"),
//                 IssuedBy = session.full_name ?? string.Empty,
//                 BillingPartyCode = tempLine.ttl_billing_party ?? string.Empty,
//                 TransportMode = shipment.shp_transport_mode ?? string.Empty,
//                 ExchangeRate = exchangeRate.HasValue ? exchangeRate.Value.ToString("0.######") : string.Empty,
//                 HomeCurrency = homeCurrency,
//                 HomeAmount = FormatCurrency(homeCurrency, homeTotal),
//                 ChargeLines = chargeLines,
//                 Currency = invoiceCurrency,
//                 SubTotal = FormatCurrency(invoiceCurrency, invoiceAmountTotal),
//                 Vat = vatTotal != 0 ? FormatCurrency(invoiceCurrency, vatTotal) : null,
//                 Total = FormatCurrency(invoiceCurrency, invoiceAmountTotal + vatTotal),
//                 IsDraft = !string.IsNullOrWhiteSpace(tempLine.ttl_post_date),
//                 BankBeneficiary = company?.name ?? string.Empty,
//                 BankName = bank?.bank_name ?? string.Empty,
//                 BankSwift = bank?.swift ?? string.Empty,
//                 BankAccountNumber = bank?.account_num ?? string.Empty,
//                 BankAddress = bank?.bank_address ?? string.Empty,
//                 CompanyAddress = BuildCompanyAddress(company),
//                 ConsolNo = consoleInfo?.con_unique_consign_ref ?? string.Empty,
//                 PoNumber = shipment.shp_po_number ?? string.Empty
//             };
//         }

//         private static string BuildBillingPartyAddress(IRepositoryService repositoryService, string billingPartyCode)
//         {
//             if (string.IsNullOrWhiteSpace(billingPartyCode)) return string.Empty;

//             var orgHeaderByCode = repositoryService.OrgHeaderRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.org_code == billingPartyCode);

//             var orgHeaderByFullName = repositoryService.OrgHeaderRepository.GetAllReadonly()
//               .FirstOrDefault(x => x.org_full_name == billingPartyCode);

//             if (orgHeaderByCode == null && orgHeaderByFullName == null) return billingPartyCode;

//             var orgHeader = orgHeaderByCode == null ? orgHeaderByFullName : orgHeaderByCode;
//             if (orgHeader == null) return billingPartyCode;

//             var orgAddress = repositoryService.OrgAddressRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.org_header == orgHeader.pk && x.address_type == "OFC");

//             orgAddress ??= repositoryService.OrgAddressRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.org_header == orgHeader.pk);

//             if (orgAddress == null) return orgHeader.org_full_name ?? billingPartyCode;

//             var sb = new StringBuilder();
//             if (!string.IsNullOrWhiteSpace(orgAddress.company_name))
//                 sb.AppendLine(orgAddress.company_name);

//             else if (!string.IsNullOrWhiteSpace(orgHeader.org_full_name))
//                 sb.AppendLine(orgHeader.org_full_name);

//             AppendIfNotEmpty(sb, orgAddress.address1);
//             AppendIfNotEmpty(sb, orgAddress.address2);
//             AppendIfNotEmpty(sb, orgAddress.address3);

//             var cityLine = string.Join(", ",
//                 new[] { orgAddress.city, orgAddress.state, orgAddress.postal_code, orgAddress.country_code }
//                     .Where(s => !string.IsNullOrWhiteSpace(s)));
//             AppendIfNotEmpty(sb, cityLine);

//             return sb.ToString().TrimEnd();
//         }

//         private static string BuildCompanyAddress(SYS_COMPANY company)
//         {
//             if (company == null) return string.Empty;

//             var parts = new[]
//                 {
//                     company.address1, company.address2, company.address3,
//                     company.city, company.state, company.postal_code, company.country_code
//                 }
//                 .Where(s => !string.IsNullOrWhiteSpace(s));
//             return string.Join(", ", parts);
//         }

//         private static string BuildContainerSealNos(List<CTR_CONTAINER> containers)
//         {
//             if (containers == null || containers.Count == 0) return string.Empty;

//             var parts = containers.Select(c =>
//             {
//                 var seal = string.IsNullOrWhiteSpace(c.ctr_seal_num) ? "" : $" / {c.ctr_seal_num}";
//                 return $"{c.ctr_container_num}{seal}";
//             });
//             return string.Join(", ", parts);
//         }

//         private static string BuildPacJobPacingSealNos(List<PAC_JOB_PACKING> pacJobPacking)
//         {
//             if (pacJobPacking == null || pacJobPacking.Count == 0) return string.Empty;

//             var parts = pacJobPacking.Select(c =>
//             {
//                 var seal = string.IsNullOrWhiteSpace(c.pac_seal_num) ? "" : $" / {c.pac_seal_num}";
//                 return $"{c.pac_container_num}{seal}";
//             });
//             return string.Join(", ", parts);
//         }

//         private static void AppendIfNotEmpty(StringBuilder sb, string value)
//         {
//             if (!string.IsNullOrWhiteSpace(value))
//                 sb.AppendLine(value);
//         }

//         private static string FormatCurrency(string currency, decimal amount)
//         {
//             var formatted = amount.ToString("#,##0.00");
//             return string.IsNullOrWhiteSpace(currency) ? formatted : $"{currency} {formatted}";
//         }

//         private static string FormatDecimal(decimal? value, string unit)
//         {
//             if (!value.HasValue) return string.Empty;
//             return string.IsNullOrWhiteSpace(unit)
//                 ? value.Value.ToString("0.####")
//                 : $"{value.Value:0.####} {unit}";
//         }

//         private static string BuildLogoDataUri()
//         {
//             return "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQAAAQABAAD/2wBDAAIBAQIBAQICAgICAgICAwUDAwMDAwYEBAMFBwYHBwcGBwcICQsJCAgKCAcHCg0KCgsMDAwMBwkODw0MDgsMDAz/2wBDAQICAgMDAwYDAwYMCAcIDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAz/wAARCACSAW4DASIAAhEBAxEB/8QAHwAAAQUBAQEBAQEAAAAAAAAAAAECAwQFBgcICQoL/8QAtRAAAgEDAwIEAwUFBAQAAAF9AQIDAAQRBRIhMUEGE1FhByJxFDKBkaEII0KxwRVS0fAkM2JyggkKFhcYGRolJicoKSo0NTY3ODk6Q0RFRkdISUpTVFVWV1hZWmNkZWZnaGlqc3R1dnd4eXqDhIWGh4iJipKTlJWWl5iZmqKjpKWmp6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uHi4+Tl5ufo6erx8vP09fb3+Pn6/8QAHwEAAwEBAQEBAQEBAQAAAAAAAAECAwQFBgcICQoL/8QAtREAAgECBAQDBAcFBAQAAQJ3AAECAxEEBSExBhJBUQdhcRMiMoEIFEKRobHBCSMzUvAVYnLRChYkNOEl8RcYGRomJygpKjU2Nzg5OkNERUZHSElKU1RVVldYWVpjZGVmZ2hpanN0dXZ3eHl6goOEhYaHiImKkpOUlZaXmJmaoqOkpaanqKmqsrO0tba3uLm6wsPExcbHyMnK0tPU1dbX2Nna4uPk5ebn6Onq8vP09fb3+Pn6/9oADAMBAAIRAxEAPwD9+KKKKAJKKAc0UXAKKKKjnAKKKKakgCik3Clo5gCiiimmAUUUUwCiiigAooooAKKKKACiiigAooooAKKKKACiiigAooooAKKKKACiiigAooooAKKKKACiiigAooooAKKKKAI6KKKAHp90UtFFABRRRQAUUUUAFFFFABRRRQAUUUUAFFFFABRRRQAUUUUAFFFFABRRRQAUUUUAFFFFABRRRQB//Z";
//         }

//         private static (string CompanyName, string Address) BuildBillingPartyInfo(IRepositoryService repositoryService, string billingPartyCode)
//         {
//             if (string.IsNullOrWhiteSpace(billingPartyCode))
//                 return (string.Empty, string.Empty);

//             var orgHeaderByCode = repositoryService.OrgHeaderRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.org_code == billingPartyCode);

//             var orgHeaderByFullName = repositoryService.OrgHeaderRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.org_full_name == billingPartyCode);

//             if (orgHeaderByCode == null && orgHeaderByFullName == null)
//                 return (billingPartyCode, string.Empty);

//             var orgHeader = orgHeaderByCode ?? orgHeaderByFullName;

//             if (orgHeader == null)
//                 return (billingPartyCode, string.Empty);

//             var orgAddress = repositoryService.OrgAddressRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.org_header == orgHeader.pk && x.address_type == "OFC");

//             orgAddress ??= repositoryService.OrgAddressRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.org_header == orgHeader.pk);

//             var companyName = string.Empty;

//             if (orgAddress != null && !string.IsNullOrWhiteSpace(orgAddress.company_name))
//             {
//                 companyName = orgAddress.company_name;
//             }
//             else if (!string.IsNullOrWhiteSpace(orgHeader.org_full_name))
//             {
//                 companyName = orgHeader.org_full_name;
//             }
//             else
//             {
//                 companyName = billingPartyCode;
//             }

//             if (orgAddress == null)
//                 return (companyName, string.Empty);

//             var sb = new StringBuilder();

//             AppendIfNotEmpty(sb, orgAddress.address1);
//             AppendIfNotEmpty(sb, orgAddress.address2);
//             AppendIfNotEmpty(sb, orgAddress.address3);

//             var cityLine = string.Join(", ",
//                 new[]
//                 {
//             orgAddress.city,
//             orgAddress.state,
//             orgAddress.postal_code,
//             orgAddress.country_code
//                 }
//                 .Where(s => !string.IsNullOrWhiteSpace(s)));

//             AppendIfNotEmpty(sb, cityLine);

//             return (companyName, sb.ToString().TrimEnd());
//         }


//         private static string GetBranchLogoDataUri(
//        IRepositoryService repositoryService,
//        UserSessionInfoDto session,
//        string contentRootPath)
//         {
//             //session.branch_code = "WCG";
//             var logoFileName = string.Empty;

//             //if (session != null && !string.IsNullOrWhiteSpace(session.branch_code))
//             //{
//             //    var branchInfo = repositoryService.SysBranchRepository.GetAllReadonly()
//             //        .FirstOrDefault(x => x.code == session.branch_code);

//             //    if (branchInfo != null && !string.IsNullOrWhiteSpace(branchInfo.invoice_logo))
//             //    {
//             //        logoFileName = Path.GetFileName(branchInfo.invoice_logo);
//             //    }
//             //}

//             // 数据库没有查到 logo，就用默认 logo.png
//             if (string.IsNullOrWhiteSpace(logoFileName))
//             {
//                 logoFileName = "PDF_INV_000001.png";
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
//                     "PDF_INV_000001.png");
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
