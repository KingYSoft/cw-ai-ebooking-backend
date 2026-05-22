using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init19 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bkg_booking",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    bkg_is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    bkg_transport_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "transport mode"),
                    bkg_shipment_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_phase = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_consign_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_cargo_receipt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_consol_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_house_bill = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_shipment_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_is_forward_registered = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    bkg_booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_goods_description = table.Column<string>(type: "ntext", nullable: true),
                    bkg_marks_nos = table.Column<string>(type: "ntext", nullable: true),
                    bkg_goods_value = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    bkg_goods_value_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_insurance_value = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    bkg_insurance_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_packing_order = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_release_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_export_depot_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_import_depot_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_booking_party = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_tranship_agent_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_delivery_agent_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_a_rcv = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_etd = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_cargo_ready = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_est_pickup = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_est_delivery = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_client_requested_eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_freight_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_inco = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_additional_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_packing_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_actual_volume = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    bkg_unit_of_volume = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_actual_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    bkg_unit_of_weight = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_actual_chargeable = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    bkg_volume_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    bkg_volume_factor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_total_package_count = table.Column<int>(type: "int", nullable: true),
                    bkg_outer_packs = table.Column<int>(type: "int", nullable: true),
                    bkg_pack_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_shipped_on_board = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_shipped_on_board_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_hbl_container_pack_mode_override = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_warehouse_location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_coload_master_shipment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_split_switch_shipment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_is_split_shipment = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    bkg_one_time_quote = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_origin = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_place_of_receipt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_place_of_delivery = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_load_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_discharge_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_carrier_contract_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_preferred_carrier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_booking_allocation_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_container_load_plan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_company_tariff_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_supplier_booking = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_gateway_service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_delivery_due_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bkg_transit_time = table.Column<int>(type: "int", nullable: true),
                    bkg_transit_time_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("bkg_booking_pk", x => x.Id);
                },
                comment: "booking");

            migrationBuilder.CreateIndex(
                name: "IX_bkg_booking_pk",
                table: "bkg_booking",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bkg_booking");
        }
    }
}
