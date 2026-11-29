using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init136 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "create_user",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "ebooking_sys_user");

            migrationBuilder.AddColumn<string>(
                name: "bkg_status",
                table: "ebooking_bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ebooking_whs_order",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    wso_is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    wso_transport_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "transport mode"),
                    wso_shipment_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_consign_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_cargo_receipt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_house_bill = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_shipment_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_goods_description = table.Column<string>(type: "ntext", nullable: true),
                    wso_marks_nos = table.Column<string>(type: "ntext", nullable: true),
                    wso_goods_value = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wso_goods_value_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_insurance_value = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wso_insurance_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_release_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_booking_party = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_etd = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_cargo_ready = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_est_pickup = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_est_delivery = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_client_requested_eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_freight_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_inco = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_additional_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_packing_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_actual_volume = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wso_unit_of_volume = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_actual_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wso_unit_of_weight = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_actual_chargeable = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wso_actual_chargeable_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_volume_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wso_volume_weight_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_volume_factor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_total_package_count = table.Column<int>(type: "int", nullable: true),
                    wso_outer_packs = table.Column<int>(type: "int", nullable: true),
                    wso_pack_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_pack_type_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_delivery_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_warehouse_location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_is_split = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    wso_origin = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_origin_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_destination_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_place_of_receipt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_place_of_receipt_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_place_of_delivery = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_place_of_delivery_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_load_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_load_port_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_discharge_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_discharge_port_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_supplier_booking = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_delivery_due_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_doc_cut_off_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_port_cargo_cut_off_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_so_confirm_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_vgm_cut_off_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_so_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    wso_po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_whs_order_pk", x => x.Id);
                },
                comment: "ebooking whs order");

            migrationBuilder.CreateTable(
                name: "ebooking_whs_order_item",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    woi_parent_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_buyer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_seller = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_item = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_desc = table.Column<string>(type: "ntext", nullable: true),
                    woi_market = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_plant_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_packlist_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_gross_wt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    woi_gw_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_net_wt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    woi_nw_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_volume = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    woi_vol_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_outer_pack = table.Column<int>(type: "int", nullable: true),
                    woi_inner_pack = table.Column<int>(type: "int", nullable: true),
                    woi_outpack_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_innerpack_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_pieces = table.Column<int>(type: "int", nullable: true),
                    woi_is_palletization = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    woi_is_battery_included = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    woi_is_dg = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    woi_dg_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_dg_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_invoice_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    woi_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_whs_order_item_pk", x => x.Id);
                },
                comment: "ebooking whs order item");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_bkg_booking_bkg_status",
                table: "ebooking_bkg_booking",
                column: "bkg_status");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_whs_order_pk",
                table: "ebooking_whs_order",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_whs_order_wso_is_cancelled",
                table: "ebooking_whs_order",
                column: "wso_is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_whs_order_wso_is_cancelled_wso_org_header_pk",
                table: "ebooking_whs_order",
                columns: new[] { "wso_is_cancelled", "wso_org_header_pk" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_whs_order_wso_status",
                table: "ebooking_whs_order",
                column: "wso_status");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_whs_order_item_pk",
                table: "ebooking_whs_order_item",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_whs_order_item_woi_org_header_pk",
                table: "ebooking_whs_order_item",
                column: "woi_org_header_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_whs_order_item_woi_parent_id_woi_parent_table",
                table: "ebooking_whs_order_item",
                columns: new[] { "woi_parent_id", "woi_parent_table" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_whs_order");

            migrationBuilder.DropTable(
                name: "ebooking_whs_order_item");

            migrationBuilder.DropIndex(
                name: "IX_ebooking_bkg_booking_bkg_status",
                table: "ebooking_bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_status",
                table: "ebooking_bkg_booking");

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
