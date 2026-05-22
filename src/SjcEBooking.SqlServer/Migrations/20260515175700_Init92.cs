using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init92 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "whs_order",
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
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_order_pk", x => x.Id);
                },
                comment: "whs order");

            migrationBuilder.CreateTable(
                name: "whs_order_item",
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
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_order_item_pk", x => x.Id);
                },
                comment: "whs order item");

            migrationBuilder.CreateTable(
                name: "whs_po",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    wpo_is_cancel = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    wpo_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_is_priority = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    wpo_is_released = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    wpo_origin_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_origin_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_destination_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_destination_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_loading_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_loading_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_discharge_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_discharge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_ex_required_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_in_store_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_incoterm = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_booking_conf_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_booking_con_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_invoice_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_invoice_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_transport_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_container_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_outer_packs = table.Column<int>(type: "int", nullable: true),
                    wpo_outer_packs_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wpo_weight_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_total_volume = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wpo_total_volume_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_shipment_start = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_shipment_end = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_buyer_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_buyer_address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_buyer_address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_buyer_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_buyer_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_buyer_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_buyer_country_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_buyer_country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_buyer_external_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_seller_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_seller_address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_seller_address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_seller_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_seller_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_seller_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_seller_country_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_seller_country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_seller_external_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_pickup_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_pickup_address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_pickup_address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_pickup_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_pickup_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_pickup_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_pickup_country_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_pickup_country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_pickup_external_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_delivery_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_delivery_address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_delivery_address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_delivery_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_delivery_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_delivery_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_delivery_country_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_delivery_country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_delivery_external_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_control_party_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_control_party_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_teu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpo_ship_to_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_po_pk", x => x.Id);
                },
                comment: "whs po");

            migrationBuilder.CreateTable(
                name: "whs_po_line",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    wpl_po = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_line_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_product_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_product_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_line_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_exp_qty = table.Column<int>(type: "int", nullable: true),
                    wpl_qty_booked = table.Column<int>(type: "int", nullable: true),
                    wpl_qty_packed = table.Column<int>(type: "int", nullable: true),
                    wpl_ordered_qty = table.Column<int>(type: "int", nullable: true),
                    wpl_qty_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_inner_pack = table.Column<int>(type: "int", nullable: true),
                    wpl_item_price = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wpl_line_price = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wpl_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_sub_line_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_volume = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wpl_volume_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wpl_weight_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_additional_info = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_special_int = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_additiona_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_incoterm = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_confirm_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_required_ex_works = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_required_in_store = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_ship_start_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_ship_end_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_width = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wpl_height = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wpl_length = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    wpl_hs_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_priority_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_early_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wpl_late_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_po_line_pk", x => x.Id);
                },
                comment: "whs po line");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_pk",
                table: "whs_order",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_wso_is_cancelled",
                table: "whs_order",
                column: "wso_is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_item_pk",
                table: "whs_order_item",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_item_woi_parent_id_woi_parent_table",
                table: "whs_order_item",
                columns: new[] { "woi_parent_id", "woi_parent_table" });

            migrationBuilder.CreateIndex(
                name: "IX_whs_po_pk",
                table: "whs_po",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_po_wpo_is_cancel",
                table: "whs_po",
                column: "wpo_is_cancel");

            migrationBuilder.CreateIndex(
                name: "IX_whs_po_line_pk",
                table: "whs_po_line",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_po_line_wpl_po",
                table: "whs_po_line",
                column: "wpl_po");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_order");

            migrationBuilder.DropTable(
                name: "whs_order_item");

            migrationBuilder.DropTable(
                name: "whs_po");

            migrationBuilder.DropTable(
                name: "whs_po_line");
        }
    }
}
