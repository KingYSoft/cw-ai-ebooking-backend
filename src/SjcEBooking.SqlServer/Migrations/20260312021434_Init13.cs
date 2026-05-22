using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "con_arrival_cto_address",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_arrival_unpack_cfs_transport",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_arrival_unpack_cfs_transport_address",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_carrier_booking_office",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_co_load_address",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_co_load_booking_reference",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_consol_chargeable_rate",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_consol_status",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_container_yard_empty_pickup_address",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_container_yard_empty_return_address",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_corrected_consol_volume",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_corrected_consol_volume_unit",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_corrected_consol_weight",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_corrected_consol_weight_unit",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_creditor",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_creditor_address",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_date_first_foreign_port",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_date_last_foreign_port",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_date_port_of_first_arrival",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_departure_cto_address",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_departure_pack_cfs_transport",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_departure_pack_cfs_transport_address",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_electronic_bill_of_lading_reference",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_electronic_bill_of_lading_terms",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_electronic_bill_of_lading_type",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_gateway_service_level",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_is_cfs",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_is_forwarding",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_is_neutral_master",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_master_bill_issue_date",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_master_bill_issue_place",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_master_bill_num_no_scac",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_max_allowable_package_height",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_max_allowable_package_length",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_max_allowable_package_unit",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_max_allowable_package_width",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_mblawb_charges_display",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_no_copy_bills",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_no_original_bills",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_override_consol_chargeable",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_override_security_declaration_defaults",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_pack_depot_address",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_pack_depot_dispatch_requested",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_pack_depot_receipt_requested",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_package_grouping",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_phase",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_receiving_forwarder_contact",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_receiving_forwarder_handling_type",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_required_temperature_maximum",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_required_temperature_minimum",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_requires_temperature_control",
                table: "con_consol");

            migrationBuilder.RenameColumn(
                name: "con_unpack_depot_receipt_requested",
                table: "con_consol",
                newName: "con_voyage");

            migrationBuilder.RenameColumn(
                name: "con_unpack_depot_dispatch_requested",
                table: "con_consol",
                newName: "con_vessel");

            migrationBuilder.RenameColumn(
                name: "con_unpack_depot_address",
                table: "con_consol",
                newName: "con_origin");

            migrationBuilder.RenameColumn(
                name: "con_total_shipment_count_check",
                table: "con_consol",
                newName: "con_total_vw");

            migrationBuilder.RenameColumn(
                name: "con_total_shipment_chargeable_unit",
                table: "con_consol",
                newName: "con_etd");

            migrationBuilder.RenameColumn(
                name: "con_total_shipment_chargable_check",
                table: "con_consol",
                newName: "con_total_gw");

            migrationBuilder.RenameColumn(
                name: "con_total_shipment_act_weight_check",
                table: "con_consol",
                newName: "con_total_cw");

            migrationBuilder.RenameColumn(
                name: "con_total_shipment_act_volume_check",
                table: "con_consol",
                newName: "con_total_cbm");

            migrationBuilder.RenameColumn(
                name: "con_total_shipment_act_other_unit",
                table: "con_consol",
                newName: "con_eta");

            migrationBuilder.RenameColumn(
                name: "con_shipping_line_address",
                table: "con_consol",
                newName: "con_destination");

            migrationBuilder.RenameColumn(
                name: "con_sending_forwarder_handling_type",
                table: "con_consol",
                newName: "con_coload_ref");

            migrationBuilder.RenameColumn(
                name: "con_sending_forwarder_contact",
                table: "con_consol",
                newName: "con_coload_agent");

            migrationBuilder.RenameColumn(
                name: "con_screening_status",
                table: "con_consol",
                newName: "con_carrier");

            migrationBuilder.RenameColumn(
                name: "con_required_temperature_unit",
                table: "con_consol",
                newName: "con_booking_agent");

            migrationBuilder.AddColumn<int>(
                name: "con_total_packs",
                table: "con_consol",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "con_total_shipmentcount",
                table: "con_consol",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "con_total_packs",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_total_shipmentcount",
                table: "con_consol");

            migrationBuilder.RenameColumn(
                name: "con_voyage",
                table: "con_consol",
                newName: "con_unpack_depot_receipt_requested");

            migrationBuilder.RenameColumn(
                name: "con_vessel",
                table: "con_consol",
                newName: "con_unpack_depot_dispatch_requested");

            migrationBuilder.RenameColumn(
                name: "con_total_vw",
                table: "con_consol",
                newName: "con_total_shipment_count_check");

            migrationBuilder.RenameColumn(
                name: "con_total_gw",
                table: "con_consol",
                newName: "con_total_shipment_chargable_check");

            migrationBuilder.RenameColumn(
                name: "con_total_cw",
                table: "con_consol",
                newName: "con_total_shipment_act_weight_check");

            migrationBuilder.RenameColumn(
                name: "con_total_cbm",
                table: "con_consol",
                newName: "con_total_shipment_act_volume_check");

            migrationBuilder.RenameColumn(
                name: "con_origin",
                table: "con_consol",
                newName: "con_unpack_depot_address");

            migrationBuilder.RenameColumn(
                name: "con_etd",
                table: "con_consol",
                newName: "con_total_shipment_chargeable_unit");

            migrationBuilder.RenameColumn(
                name: "con_eta",
                table: "con_consol",
                newName: "con_total_shipment_act_other_unit");

            migrationBuilder.RenameColumn(
                name: "con_destination",
                table: "con_consol",
                newName: "con_shipping_line_address");

            migrationBuilder.RenameColumn(
                name: "con_coload_ref",
                table: "con_consol",
                newName: "con_sending_forwarder_handling_type");

            migrationBuilder.RenameColumn(
                name: "con_coload_agent",
                table: "con_consol",
                newName: "con_sending_forwarder_contact");

            migrationBuilder.RenameColumn(
                name: "con_carrier",
                table: "con_consol",
                newName: "con_screening_status");

            migrationBuilder.RenameColumn(
                name: "con_booking_agent",
                table: "con_consol",
                newName: "con_required_temperature_unit");

            migrationBuilder.AddColumn<string>(
                name: "con_arrival_cto_address",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_arrival_unpack_cfs_transport",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_arrival_unpack_cfs_transport_address",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_carrier_booking_office",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_co_load_address",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_co_load_booking_reference",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_consol_chargeable_rate",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_consol_status",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_container_yard_empty_pickup_address",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_container_yard_empty_return_address",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_corrected_consol_volume",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_corrected_consol_volume_unit",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_corrected_consol_weight",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_corrected_consol_weight_unit",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_creditor",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_creditor_address",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_date_first_foreign_port",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_date_last_foreign_port",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_date_port_of_first_arrival",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_departure_cto_address",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_departure_pack_cfs_transport",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_departure_pack_cfs_transport_address",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_electronic_bill_of_lading_reference",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_electronic_bill_of_lading_terms",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_electronic_bill_of_lading_type",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_gateway_service_level",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "con_is_cfs",
                table: "con_consol",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "con_is_forwarding",
                table: "con_consol",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "con_is_neutral_master",
                table: "con_consol",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "con_master_bill_issue_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_master_bill_issue_place",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_master_bill_num_no_scac",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_max_allowable_package_height",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_max_allowable_package_length",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_max_allowable_package_unit",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_max_allowable_package_width",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_mblawb_charges_display",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_no_copy_bills",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_no_original_bills",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_override_consol_chargeable",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_override_security_declaration_defaults",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_pack_depot_address",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_pack_depot_dispatch_requested",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_pack_depot_receipt_requested",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_package_grouping",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_phase",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_receiving_forwarder_contact",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_receiving_forwarder_handling_type",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_required_temperature_maximum",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_required_temperature_minimum",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_requires_temperature_control",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);
        }
    }
}
