
// using Abp.Application.Services.Dto;
// using Abp.Domain.Entities;
// using SjcEBooking.Application.Po.Dto;
// using System.Collections.Generic;
// using System.Text.Json.Serialization;

// namespace SjcEBooking.Application.Booking.Dto
// {
//     public class BookingOcrNewBookingOutput : BookingTblOutputDto
//     { }


//     // 根对象
//     public class BookingOcrNewBookingResponse
//     {
//         [JsonPropertyName("booking_sea")]
//         public BookingOcrNewBookingSea BookingSea { get; set; }
//     }

//     // 海运订舱主信息
//     public class BookingOcrNewBookingSea
//     {
//         [JsonPropertyName("booking_number")]
//         public string BookingNumber { get; set; }

//         [JsonPropertyName("cargo_details")]
//         public List<BookingOcrNewBookingCargoDetail> CargoDetails { get; set; }

//         [JsonPropertyName("cbm")]
//         public string Cbm { get; set; }

//         [JsonPropertyName("consignee")]
//         public BookingOcrNewBookingConsignee Consignee { get; set; }

//         [JsonPropertyName("containers")]
//         public List<BookingOcrNewBookingContainer> Containers { get; set; }

//         [JsonPropertyName("contract_no")]
//         public string ContractNo { get; set; }

//         [JsonPropertyName("country_of_origin")]
//         public string CountryOfOrigin { get; set; }

//         [JsonPropertyName("description_of_goods")]
//         public string DescriptionOfGoods { get; set; }

//         [JsonPropertyName("export_references")]
//         public string ExportReferences { get; set; }

//         [JsonPropertyName("freight_terms")]
//         public string FreightTerms { get; set; }

//         [JsonPropertyName("gross_weight")]
//         public string GrossWeight { get; set; }

//         [JsonPropertyName("gross_weight_unit")]
//         public string GrossWeightUnit { get; set; }

//         [JsonPropertyName("hs_code")]
//         public string HsCode { get; set; }

//         [JsonPropertyName("movement_type")]
//         public string MovementType { get; set; }

//         [JsonPropertyName("no_of_pkgs")]
//         public string NoOfPkgs { get; set; }

//         [JsonPropertyName("notify_party")]
//         public BookingOcrNewBookingNotifyParty NotifyParty { get; set; }

//         [JsonPropertyName("place_and_date_of_issue")]
//         public BookingOcrNewBookingPlaceAndDateOfIssue PlaceAndDateOfIssue { get; set; }

//         [JsonPropertyName("place_of_receipt")]
//         public BookingOcrNewBookingPortInfo PlaceOfReceipt { get; set; }

//         [JsonPropertyName("port_of_delivery")]
//         public BookingOcrNewBookingPortInfo PortOfDelivery { get; set; }

//         [JsonPropertyName("port_of_discharge")]
//         public BookingOcrNewBookingPortInfo PortOfDischarge { get; set; }

//         [JsonPropertyName("port_of_loading")]
//         public BookingOcrNewBookingPortInfo PortOfLoading { get; set; }

//         [JsonPropertyName("ship_to")]
//         public BookingOcrNewBookingShipTo ShipTo { get; set; }

//         [JsonPropertyName("shipper")]
//         public BookingOcrNewBookingShipper Shipper { get; set; }

//         [JsonPropertyName("special_clauses")]
//         public string SpecialClauses { get; set; }

//         [JsonPropertyName("total_number_of_containers")]
//         public string TotalNumberOfContainers { get; set; }
//     }

//     // 货物明细
//     public class BookingOcrNewBookingCargoDetail
//     {
//         [JsonPropertyName("description")]
//         public string Description { get; set; }

//         [JsonPropertyName("gross_weight")]
//         public string GrossWeight { get; set; }

//         [JsonPropertyName("gross_weight_unit")]
//         public string GrossWeightUnit { get; set; }

//         [JsonPropertyName("marks_and_numbers")]
//         public string MarksAndNumbers { get; set; }

//         [JsonPropertyName("measurement_cbm")]
//         public string MeasurementCbm { get; set; }

//         [JsonPropertyName("package_type")]
//         public string PackageType { get; set; }

//         [JsonPropertyName("pcs")]
//         public string Pcs { get; set; }

//         [JsonPropertyName("quantity")]
//         public string Quantity { get; set; }
//     }

//     // 收货人
//     public class BookingOcrNewBookingConsignee
//     {
//         [JsonPropertyName("address1")]
//         public string Address1 { get; set; }

//         [JsonPropertyName("address2")]
//         public string Address2 { get; set; }

//         [JsonPropertyName("address3")]
//         public string Address3 { get; set; }

//         [JsonPropertyName("address4")]
//         public string Address4 { get; set; }

//         [JsonPropertyName("city")]
//         public string City { get; set; }

//         [JsonPropertyName("country_code")]
//         public string CountryCode { get; set; }

//         [JsonPropertyName("email")]
//         public string Email { get; set; }

//         [JsonPropertyName("eori")]
//         public string Eori { get; set; }

//         [JsonPropertyName("fax")]
//         public string Fax { get; set; }

//         [JsonPropertyName("name")]
//         public string Name { get; set; }

//         [JsonPropertyName("phone")]
//         public string Phone { get; set; }

//         [JsonPropertyName("postal_code")]
//         public string PostalCode { get; set; }

//         [JsonPropertyName("state")]
//         public string State { get; set; }
//     }

//     // 通知方
//     public class BookingOcrNewBookingNotifyParty
//     {
//         [JsonPropertyName("address1")]
//         public string Address1 { get; set; }

//         [JsonPropertyName("address2")]
//         public string Address2 { get; set; }

//         [JsonPropertyName("address3")]
//         public string Address3 { get; set; }

//         [JsonPropertyName("address4")]
//         public string Address4 { get; set; }

//         [JsonPropertyName("city")]
//         public string City { get; set; }

//         [JsonPropertyName("country_code")]
//         public string CountryCode { get; set; }

//         [JsonPropertyName("email")]
//         public string Email { get; set; }

//         [JsonPropertyName("eori")]
//         public string Eori { get; set; }

//         [JsonPropertyName("fax")]
//         public string Fax { get; set; }

//         [JsonPropertyName("name")]
//         public string Name { get; set; }

//         [JsonPropertyName("phone")]
//         public string Phone { get; set; }

//         [JsonPropertyName("postal_code")]
//         public string PostalCode { get; set; }

//         [JsonPropertyName("state")]
//         public string State { get; set; }
//     }

//     // 签发地点与日期
//     public class BookingOcrNewBookingPlaceAndDateOfIssue
//     {
//         [JsonPropertyName("booking_date")]
//         public string BookingDate { get; set; }

//         [JsonPropertyName("cargo_ready_date")]
//         public string CargoReadyDate { get; set; }

//         [JsonPropertyName("issue_date")]
//         public string IssueDate { get; set; }

//         [JsonPropertyName("place")]
//         public string Place { get; set; }
//     }

//     // 港口通用结构
//     public class BookingOcrNewBookingPortInfo
//     {
//         [JsonPropertyName("name")]
//         public string Name { get; set; }

//         [JsonPropertyName("unloc_code")]
//         public string UnlocCode { get; set; }
//     }

//     // 送达方
//     public class BookingOcrNewBookingShipTo
//     {
//         [JsonPropertyName("address1")]
//         public string Address1 { get; set; }

//         [JsonPropertyName("address2")]
//         public string Address2 { get; set; }

//         [JsonPropertyName("address3")]
//         public string Address3 { get; set; }

//         [JsonPropertyName("address4")]
//         public string Address4 { get; set; }

//         [JsonPropertyName("city")]
//         public string City { get; set; }

//         [JsonPropertyName("country_code")]
//         public string CountryCode { get; set; }

//         [JsonPropertyName("email")]
//         public string Email { get; set; }

//         [JsonPropertyName("fax")]
//         public string Fax { get; set; }

//         [JsonPropertyName("name")]
//         public string Name { get; set; }

//         [JsonPropertyName("phone")]
//         public string Phone { get; set; }

//         [JsonPropertyName("postal_code")]
//         public string PostalCode { get; set; }

//         [JsonPropertyName("state")]
//         public string State { get; set; }
//     }

//     // 发货人
//     public class BookingOcrNewBookingShipper
//     {
//         [JsonPropertyName("address1")]
//         public string Address1 { get; set; }

//         [JsonPropertyName("address2")]
//         public string Address2 { get; set; }

//         [JsonPropertyName("address3")]
//         public string Address3 { get; set; }

//         [JsonPropertyName("address4")]
//         public string Address4 { get; set; }

//         [JsonPropertyName("city")]
//         public string City { get; set; }

//         [JsonPropertyName("country_code")]
//         public string CountryCode { get; set; }

//         [JsonPropertyName("email")]
//         public string Email { get; set; }

//         [JsonPropertyName("eori")]
//         public string Eori { get; set; }

//         [JsonPropertyName("fax")]
//         public string Fax { get; set; }

//         [JsonPropertyName("name")]
//         public string Name { get; set; }

//         [JsonPropertyName("phone")]
//         public string Phone { get; set; }

//         [JsonPropertyName("postal_code")]
//         public string PostalCode { get; set; }

//         [JsonPropertyName("state")]
//         public string State { get; set; }
//     }

//     public class BookingOcrNewBookingContainer { }
// }