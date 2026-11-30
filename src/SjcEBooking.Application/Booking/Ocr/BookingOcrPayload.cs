using Microsoft.EntityFrameworkCore;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Booking.Ocr
{
    public sealed class BookingOcrPayload
    {
        public EBOOKING_BKG_BOOKING Booking { get; init; }
        public ADD_JOB_ADDRESS Shipper { get; init; }
        public ADD_JOB_ADDRESS Consignee { get; init; }
        public string ShipperName => Shipper?.add_address_name;
        public string ConsigneeName => Consignee?.add_address_name;
        public ADD_JOB_ADDRESS NotifyParty { get; init; }
        public List<PAC_JOB_PACKING> Packings { get; init; }

        public static bool TryParse(string json, out BookingOcrPayload result, bool requireBookingData = true)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(json)) return false;
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return false;
                var bookingKey = "booking_sea";
                var sea = Child(doc.RootElement, bookingKey);
                if (sea.ValueKind != JsonValueKind.Object)
                {
                    var bookingType = doc.RootElement.EnumerateObject().FirstOrDefault(x =>
                        x.Name.StartsWith("booking_", StringComparison.OrdinalIgnoreCase) && x.Value.ValueKind == JsonValueKind.Object);
                    if (bookingType.Value.ValueKind != JsonValueKind.Object) return false;
                    bookingKey = bookingType.Name;
                    sea = bookingType.Value;
                }
                if (sea.ValueKind != JsonValueKind.Object) return false;
                var nested = Child(sea, bookingKey);
                if (nested.ValueKind == JsonValueKind.Object) sea = nested;
                if (requireBookingData && !HasBookingData(sea)) return false;

                var containers = Array(sea, "containers");
                var cargos = Array(sea, "cargo_details");
                var packing = new List<PAC_JOB_PACKING>();
                for (var i = 0; i < Math.Max(containers.Count, cargos.Count); i++)
                {
                    var container = i < containers.Count ? containers[i] : default;
                    var cargo = i < cargos.Count ? cargos[i] : default;
                    var cargoWeight = Number(cargo, "gross_weight");
                    var cargoVolume = Number(cargo, "measurement_cbm");
                    var cargoVolumeWeight = cargoWeight.HasValue && cargoVolume.HasValue ? cargoVolume.Value * 166.67m : (decimal?)null;
                    packing.Add(new PAC_JOB_PACKING
                    {
                        pac_container_type = Text(container, "container_type")?.ToUpperInvariant().Replace("'", ""),
                        pac_container_count = Integer(container, "quantity"),
                        pac_container_num = Text(container, "container_number"),
                        pac_description = Text(cargo, "description"),
                        pac_package_count = Integer(cargo, "quantity"),
                        pac_pack_type = Text(cargo, "package_type")?.ToUpperInvariant().Replace("(S)", ""),
                        pac_gross_weight = cargoWeight,
                        pac_weight_unit = WeightUnit(Text(cargo, "gross_weight_unit")),
                        pac_actual_volume_uom = cargoVolume.HasValue ? "M3" : null,
                        pac_uom = cargoVolume.HasValue ? "M3" : null,
                        pac_actual_volume = cargoVolume,
                        pac_volume_weight = cargoVolumeWeight,
                        pac_chargeable_weight = cargoVolumeWeight.HasValue ? Math.Max(cargoWeight.Value, cargoVolumeWeight.Value) : null,
                        pac_marks_and_numbers = Text(cargo, "marks_and_numbers"),
                        pac_commodity = Text(cargo, "commodity"),
                    });
                }
                if (packing.Count == 1)
                    packing[0].pac_harmonised_code = Text(sea, "hs_code");
                var cargoRows = packing.Take(cargos.Count).ToList();
                var packageTypes = cargoRows.Select(x => x.pac_pack_type).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                var freight = Text(sea, "freight_terms")?.ToUpperInvariant();
                var receipt = Child(sea, "place_of_receipt");
                var delivery = Child(sea, "port_of_delivery");
                var load = Child(sea, "port_of_loading");
                var discharge = Child(sea, "port_of_discharge");
                var weight = Number(sea, "gross_weight");
                var volume = Number(sea, "cbm");
                var volumeWeight = weight.HasValue && volume.HasValue ? volume.Value * 166.67m : (decimal?)null;
                result = new BookingOcrPayload
                {
                    Shipper = ReadParty(Child(sea, "shipper"), "SHIPPER"),
                    Consignee = ReadParty(Child(sea, "consignee"), "CONSIGNEE"),
                    NotifyParty = ReadParty(Child(sea, "notify_party"), "NOTIFY_PARTY"),
                    Packings = packing,
                    Booking = new EBOOKING_BKG_BOOKING
                    {
                        bkg_transport_mode = bookingKey["booking_".Length..].ToUpperInvariant(),
                        bkg_packing_mode = Text(sea, "container_mode")?.ToUpperInvariant(),
                        bkg_inco = Text(sea, "incoterm")?.ToUpperInvariant(),
                        bkg_freight_terms = freight switch { "PREPAID" => "PP", "COLLECT" => "CC", _ => freight },
                        bkg_cargo_ready = Text(Child(sea, "place_and_date_of_issue"), "cargo_ready_date"),
                        bkg_commodity = Text(sea, "commodity"),
                        bkg_goods_description = Text(sea, "description_of_goods"),
                        bkg_actual_weight = weight,
                        bkg_unit_of_weight = WeightUnit(Text(sea, "gross_weight_unit")),
                        bkg_actual_volume = volume,
                        bkg_unit_of_volume = volume.HasValue ? "M3" : null,
                        bkg_volume_weight = volumeWeight,
                        bkg_actual_chargeable = volumeWeight.HasValue ? Math.Max(weight.Value, volumeWeight.Value) : null,
                        bkg_total_package_count = Integer(sea, "no_of_pkgs"),
                        bkg_pack_type = packageTypes.Count == 1 && cargoRows.All(x => !string.IsNullOrWhiteSpace(x.pac_pack_type)) ? packageTypes[0] : null,
                        bkg_origin = Text(receipt, "unloc_code"),
                        bkg_origin_name = Text(receipt, "name"),
                        bkg_destination = Text(discharge, "unloc_code"),
                        bkg_destination_name = Text(discharge, "name"),
                        bkg_place_of_receipt = Text(receipt, "unloc_code"),
                        bkg_place_of_receipt_name = Text(receipt, "name"),
                        bkg_place_of_delivery = Text(delivery, "unloc_code"),
                        bkg_place_of_delivery_name = Text(delivery, "name"),
                        bkg_load_port = Text(load, "unloc_code"),
                        bkg_load_port_name = Text(load, "name"),
                        bkg_discharge_port = Text(discharge, "unloc_code"),
                        bkg_discharge_port_name = Text(discharge, "name"),
                    }
                };
                return true;
            }
            catch (JsonException) { return false; }
        }

        public async Task PopulatePackageDescriptionsAsync(IRepositoryService repositories)
        {
            if (string.IsNullOrWhiteSpace(Booking.bkg_pack_type)) return;
            var description = await repositories.PackageTypeRepository.GetAllReadonly()
                .Where(x => x.is_active == 1 && x.code == Booking.bkg_pack_type)
                .Select(x => x.desc)
                .FirstOrDefaultAsync();
            Booking.bkg_pack_type_desc = description;
            foreach (var row in Packings.Where(x =>
                string.Equals(x.pac_pack_type, Booking.bkg_pack_type, StringComparison.OrdinalIgnoreCase)))
                row.pac_pack_type_desc = description;
        }

        private static bool HasBookingData(JsonElement sea)
        {
            bool AnyText(JsonElement obj, params string[] keys) =>
                keys.Any(key => !string.IsNullOrWhiteSpace(Text(obj, key)));
            bool Party(JsonElement obj) => AnyText(obj, "name", "address1", "address2", "address3", "city", "country_code", "email", "phone");
            bool Port(JsonElement obj) => AnyText(obj, "name", "unloc_code");
            return AnyText(sea, "description_of_goods", "commodity", "incoterm", "container_mode", "freight_terms", "hs_code")
                || Number(sea, "gross_weight").HasValue || Number(sea, "cbm").HasValue || Integer(sea, "no_of_pkgs").HasValue
                || Party(Child(sea, "shipper")) || Party(Child(sea, "consignee")) || Party(Child(sea, "notify_party"))
                || Port(Child(sea, "place_of_receipt")) || Port(Child(sea, "port_of_delivery"))
                || Port(Child(sea, "port_of_loading")) || Port(Child(sea, "port_of_discharge"))
                || AnyText(Child(sea, "place_and_date_of_issue"), "cargo_ready_date")
                || Array(sea, "containers").Any(x => AnyText(x, "container_type", "container_number") || Integer(x, "quantity").HasValue)
                || Array(sea, "cargo_details").Any(x => AnyText(x, "description", "marks_and_numbers", "package_type", "commodity")
                    || Integer(x, "quantity").HasValue || Number(x, "gross_weight").HasValue || Number(x, "measurement_cbm").HasValue);
        }

        private static ADD_JOB_ADDRESS ReadParty(JsonElement value, string type)
        {
            if (value.ValueKind != JsonValueKind.Object || !HasValue(value)) return null;
            return new ADD_JOB_ADDRESS
            {
                add_address_type = type,
                add_address_name = Text(value, "name"),
                add_address1 = Text(value, "address1"),
                add_address2 = Text(value, "address2"),
                add_address3 = Text(value, "address3"),
                add_city = Text(value, "city"),
                add_state = Text(value, "state"),
                add_postal_code = Text(value, "postal_code"),
                add_country_code = Text(value, "country_code"),
                add_phone = Text(value, "phone"),
                add_fax = Text(value, "fax"),
                add_email = Text(value, "email"),
            };
        }
        private static string WeightUnit(string value) => value?.ToUpperInvariant() switch
        {
            "KGS" => "KG",
            "LBS" => "LB",
            var unit => unit
        };
        private static bool HasValue(JsonElement value) => value.ValueKind switch
        {
            JsonValueKind.Object => value.EnumerateObject().Any(x => HasValue(x.Value)),
            JsonValueKind.Array => value.EnumerateArray().Any(HasValue),
            JsonValueKind.String => !string.IsNullOrWhiteSpace(value.GetString()),
            JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => true,
            _ => false
        };
        private static JsonElement Child(JsonElement obj, string key) =>
            obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(key, out var value) ? value : default;
        private static string Text(JsonElement obj, string key)
        {
            var value = Child(obj, key);
            return value.ValueKind == JsonValueKind.String ? value.GetString()?.Trim() :
                value.ValueKind == JsonValueKind.Number ? value.GetRawText() : null;
        }
        private static int? Integer(JsonElement obj, string key) =>
            int.TryParse(Text(obj, key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;
        private static decimal? Number(JsonElement obj, string key) =>
            decimal.TryParse(Text(obj, key), NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : null;
        private static List<JsonElement> Array(JsonElement obj, string key)
        {
            var value = Child(obj, key);
            return value.ValueKind == JsonValueKind.Array ? value.EnumerateArray().ToList() : new List<JsonElement>();
        }
    }
}
