using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingOcrNewBookingOutput : EbookingBkgBookingDtoOutput
    {
        public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
        public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
        public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
        public List<PacJobPackingDtoOutput> pac_list { get; set; } = new List<PacJobPackingDtoOutput>();
    }

    public class BookingOcrNewBookingResponse
    {
        [JsonPropertyName("booking_sea")]
        public BookingOcrNewBookingSea BookingSea { get; set; }
    }

    public class BookingOcrNewBookingSea
    {
        [JsonPropertyName("cargo_details")]
        public List<BookingOcrNewBookingCargoDetail> CargoDetails { get; set; }

        [JsonPropertyName("cbm")]
        public string Cbm { get; set; }

        [JsonPropertyName("consignee")]
        public BookingOcrNewBookingAddress Consignee { get; set; }

        [JsonPropertyName("description_of_goods")]
        public string DescriptionOfGoods { get; set; }

        [JsonPropertyName("freight_terms")]
        public string FreightTerms { get; set; }

        [JsonPropertyName("gross_weight")]
        public string GrossWeight { get; set; }

        [JsonPropertyName("gross_weight_unit")]
        public string GrossWeightUnit { get; set; }

        [JsonPropertyName("no_of_pkgs")]
        public string NoOfPkgs { get; set; }

        [JsonPropertyName("notify_party")]
        public BookingOcrNewBookingAddress NotifyParty { get; set; }

        [JsonPropertyName("place_of_receipt")]
        public BookingOcrNewBookingPortInfo PlaceOfReceipt { get; set; }

        [JsonPropertyName("port_of_delivery")]
        public BookingOcrNewBookingPortInfo PortOfDelivery { get; set; }

        [JsonPropertyName("port_of_discharge")]
        public BookingOcrNewBookingPortInfo PortOfDischarge { get; set; }

        [JsonPropertyName("port_of_loading")]
        public BookingOcrNewBookingPortInfo PortOfLoading { get; set; }

        [JsonPropertyName("shipper")]
        public BookingOcrNewBookingAddress Shipper { get; set; }
    }

    public class BookingOcrNewBookingAddress
    {
        [JsonPropertyName("address1")]
        public string Address1 { get; set; }

        [JsonPropertyName("address2")]
        public string Address2 { get; set; }

        [JsonPropertyName("address3")]
        public string Address3 { get; set; }

        [JsonPropertyName("city")]
        public string City { get; set; }

        [JsonPropertyName("country_code")]
        public string CountryCode { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("fax")]
        public string Fax { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("postal_code")]
        public string PostalCode { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; }
    }

    public class BookingOcrNewBookingCargoDetail
    {
        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("gross_weight")]
        public string GrossWeight { get; set; }

        [JsonPropertyName("gross_weight_unit")]
        public string GrossWeightUnit { get; set; }

        [JsonPropertyName("marks_and_numbers")]
        public string MarksAndNumbers { get; set; }

        [JsonPropertyName("measurement_cbm")]
        public string MeasurementCbm { get; set; }

        [JsonPropertyName("package_type")]
        public string PackageType { get; set; }

        [JsonPropertyName("quantity")]
        public string Quantity { get; set; }
    }

    public class BookingOcrNewBookingPortInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("unloc_code")]
        public string UnlocCode { get; set; }
    }
}
