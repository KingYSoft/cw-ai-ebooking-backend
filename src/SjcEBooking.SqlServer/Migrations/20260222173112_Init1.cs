using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "seq_s");

            migrationBuilder.CreateTable(
                name: "add_job_address",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    add_is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1=active, 0=inactive"),
                    add_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_address_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_address_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_address_short_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_address_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_address_override = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_address3 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_postal_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_mobile = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_gov_reg_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_parent_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    add_parent_table_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("add_job_address_pk", x => x.Id);
                },
                comment: "job address");

            migrationBuilder.CreateTable(
                name: "con_consol",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    con_is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    con_consol_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_phase = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_transport_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_consol_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_agent_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_awb_service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_is_cfs = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    con_is_forwarding = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    con_is_neutral_master = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    con_unique_consign_ref = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_master_bill_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_shipped_on_board_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_master_bill_issue_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_agents_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_customs_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_con_master_consol = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_prepaid_collect = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_sending_forwarder_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_creditor_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_shipping_line_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_receiving_forwarder_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_date_last_foreign_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_date_port_of_first_arrival = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_date_first_foreign_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_arrival_unpack_cfs_transport_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_arrival_cto_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_unpack_depot_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_container_yard_empty_return_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_departure_pack_cfs_transport_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_container_yard_empty_pickup_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_pack_depot_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_departure_cto_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_load_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_discharge_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_first_foreign_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_last_foreign_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_port_of_first_arrival = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_no_original_bills = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_no_copy_bills = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_consol_cut_off_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_consol_chargeable = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_consol_chargeable_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_override_consol_chargeable = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_total_shipment_chargable_check = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_total_shipment_chargeable_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_total_shipment_act_weight_check = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_total_shipment_act_volume_check = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_total_shipment_act_other_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_total_shipment_count_check = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_corrected_consol_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_corrected_consol_weight_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_corrected_consol_volume = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_corrected_consol_volume_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_release_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_departure_pack_cfs_transport = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_arrival_unpack_cfs_transport = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_creditor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_co_load_booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_co_load_master_bill = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_co_load_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_master_bill_issue_place = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_receiving_forwarder_handling_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_sending_forwarder_handling_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_screening_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_is_hazardous = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    con_mblawb_charges_display = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_receiving_forwarder_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_sending_forwarder_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_pack_depot_dispatch_requested = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_pack_depot_receipt_requested = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_required_temperature_maximum = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_required_temperature_minimum = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_required_temperature_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_requires_temperature_control = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_unpack_depot_dispatch_requested = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_unpack_depot_receipt_requested = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_carrier_contract_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_max_allowable_package_height = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_max_allowable_package_length = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_max_allowable_package_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_max_allowable_package_width = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    con_allocation_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_carrier_booking_office = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_master_bill_num_no_scac = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_electronic_bill_of_lading_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_electronic_bill_of_lading_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_override_security_declaration_defaults = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_consol_commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_package_grouping = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_electronic_bill_of_lading_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_gateway_service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_create_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    con_create_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("con_consol_pk", x => x.Id);
                },
                comment: "consol");

            migrationBuilder.CreateTable(
                name: "csl_con_ship",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    csl_consol = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    csl_shipment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("csl_con_ship_pk", x => x.Id);
                },
                comment: "ConShip");

            migrationBuilder.CreateTable(
                name: "ctr_container",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    ctr_is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1=active, 0=inactive"),
                    ctr_is_seal_ok = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ctr_is_soc = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ctr_is_damaged = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ctr_container_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_container_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_container_quality = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_count = table.Column<int>(type: "int", nullable: true),
                    ctr_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_container_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_seal_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_consol = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_booking = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_description = table.Column<string>(type: "ntext", nullable: true),
                    ctr_pack_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_container_storage_location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_purpose = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_delivery_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_shipping_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_pack_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_release_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_empty_required = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_cy_empty_pickup = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_cy_empty_return = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_fcl_gate_in = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_fcl_on_board_vessel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_fcl_unload_from_vessel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_fcl_available = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_fcl_gate_out = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_arrival_cto_storage_start_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_empty_returned_by = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_height = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ctr_length = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ctr_width = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ctr_total_uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_gross_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ctr_gross_weight_uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_tare_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ctr_volume = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ctr_volume_uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_container_notes = table.Column<string>(type: "ntext", nullable: true),
                    ctr_delivery_sequence = table.Column<int>(type: "int", nullable: true),
                    ctr_seal_party = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ctr_empty_return_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ctr_container_pk", x => x.Id);
                },
                comment: "container");

            migrationBuilder.CreateTable(
                name: "jch_job_charge",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    jch_job = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_jh_internal_job = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ge_internal_dept = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_gb_internal_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_charge_desc = table.Column<string>(type: "ntext", nullable: true),
                    jch_cost_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_rated = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_cost_rating_override = table.Column<int>(type: "int", nullable: true),
                    jch_ts_cost_amt = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_agent_declared_cost_amt = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_home_cost_amt = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_cost_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ts_cost_ex_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_at_cost_gst_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_ts_cost_gst_amt = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_a9_cost_vat_class = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_aw_cost_wht_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_ts_cost_wht_amt = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_estimated_cost = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_ap_line_posting_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ap_invoice_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ap_invoice_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ap_number_of_supporting_documents = table.Column<int>(type: "int", nullable: true),
                    jch_payment_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_payment_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cheque_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_al_ap_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_declared_os_cost_amt = table.Column<int>(type: "int", nullable: true),
                    jch_pro_forma_cost = table.Column<int>(type: "int", nullable: true),
                    jch_sell_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_invoice_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_invoice_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ts_sell_ex_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_ts_sell_amt = table.Column<int>(type: "int", nullable: true),
                    jch_a9_sell_vat_class = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_agent_declared_sell_amt = table.Column<int>(type: "int", nullable: true),
                    jch_home_sell_amt = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_sell_rated = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_sell_rating_override = table.Column<int>(type: "int", nullable: true),
                    jch_at_sell_gst_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_aw_sell_wht_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    jch_ts_sell_wht_amt = table.Column<int>(type: "int", nullable: true),
                    jch_sell_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_al_ar_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_al_cfx_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_estimated_revenue = table.Column<int>(type: "int", nullable: true),
                    jch_is_included_in_profit_share = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_charge_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_margin_percentage = table.Column<int>(type: "int", nullable: true),
                    jch_ar_number_of_supporting_documents = table.Column<int>(type: "int", nullable: true),
                    jch_invoice_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_pro_forma_revenue = table.Column<int>(type: "int", nullable: true),
                    jch_prevent_invoice_print_grouping = table.Column<int>(type: "int", nullable: true),
                    jch_display_sequence = table.Column<int>(type: "int", nullable: true),
                    jch_ar_line_posting_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_order_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_op_product = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_product_quantity = table.Column<int>(type: "int", nullable: true),
                    jch_e6 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_govt_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_e6_gateway_sell_header = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_jch_revenue_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_line_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_invoice_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_govt_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_tax_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_tax_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_is_cost_tax_amount_overridden = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_ap_document_received_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_supply_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_supply_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cal_ap_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cal_ar_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_gb_cost_tax_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_gb_sell_tax_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_is_ap_cash_advance = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_is_ar_cash_advance = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_is_spot_cost = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_create_time_utc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_last_edit_time_utc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_last_edit_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("jch_job_charge_pk", x => x.Id);
                },
                comment: "JobCharge");

            migrationBuilder.CreateTable(
                name: "job_job",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    job_is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    job_job_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_job_local_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_ar_invoice_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_quote_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_direction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_open_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_close_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_revenue_recognized_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_is_profit_share_posted = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    job_local_charges_addr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_local_billing_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_agent_collect_addr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_profit_share_invoice = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_rep_sales = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_rep_ops = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_rep_cs = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_parent_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_parent_table_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_hold_reason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_job_pk", x => x.Id);
                },
                comment: "job");

            migrationBuilder.CreateTable(
                name: "org_address",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    short_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    company_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address3 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    postal_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mobile = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_header = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("org_address_pk", x => x.Id);
                },
                comment: "Org Address");

            migrationBuilder.CreateTable(
                name: "org_contact",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    contact_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    salutation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    language = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    social_media_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    social_media_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    gender = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_category = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mobile = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    profile_photo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_header = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("org_contact_pk", x => x.Id);
                },
                comment: "Org Contact");

            migrationBuilder.CreateTable(
                name: "org_detail",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    is_debtor = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_creditor = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ap_category = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ap_external_creditor_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ap_credit_limit = table.Column<int>(type: "int", nullable: true),
                    ap_payment_term_days = table.Column<int>(type: "int", nullable: true),
                    ap_payment_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ap_withholding_tax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ap_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bank_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_category = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_external_debtor_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_credit_limit = table.Column<int>(type: "int", nullable: true),
                    ar_temp_credit_limit_increase = table.Column<int>(type: "int", nullable: true),
                    ar_temp_credit_limit_increase_expiry = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_credit_on_hold = table.Column<int>(type: "int", nullable: true),
                    ar_credit_approved = table.Column<int>(type: "int", nullable: true),
                    ar_credit_approved_by = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_combined_statement_invoice = table.Column<int>(type: "int", nullable: true),
                    ar_credit_rating = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_use_settlement_group_credit_limit = table.Column<int>(type: "int", nullable: true),
                    ar_account_and_credit_review_due = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_eft_customs_payment_method = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_withholding_tax = table.Column<int>(type: "int", nullable: true),
                    ar_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_header = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_client_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("org_detail_pk", x => x.Id);
                },
                comment: "Org Detail");

            migrationBuilder.CreateTable(
                name: "org_header",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    org_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    org_full_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_is_consignee = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_consignor = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_transport_client = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_warehouse_client = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_forwarder = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_shipping_provider = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_air_cto = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_sea_cto = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_air_line = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_broker = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_container_yard = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_local_transport = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_shipping_line = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_container_leasing_company = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_global_account = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_national_account = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_temp_account = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_distribution_centre = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_is_vgm_contractor = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    org_language = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_category = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_screening_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_approved_by = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("org_header_pk", x => x.Id);
                },
                comment: "Org Header");

            migrationBuilder.CreateTable(
                name: "pac_job_packing",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    pac_is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    pac_package_count = table.Column<int>(type: "int", nullable: true),
                    pac_pack_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pac_container_packing_order = table.Column<int>(type: "int", nullable: true),
                    pac_gross_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    pac_weight_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pac_chargeable_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    pac_volume_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    pac_length = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    pac_height = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    pac_width = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    pac_uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pac_actual_volume = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    pac_actual_volume_uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pac_description = table.Column<string>(type: "ntext", nullable: true),
                    pac_harmonised_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pac_commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pac_marks_and_numbers = table.Column<string>(type: "ntext", nullable: true),
                    pac_shp = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pac_ref_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pac_job_packing_pk", x => x.Id);
                },
                comment: "job address");

            migrationBuilder.CreateTable(
                name: "shp_shipment",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    shp_is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    shp_transport_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "transport mode"),
                    shp_shipment_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_phase = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_consign_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_cargo_receipt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_consol_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_house_bill = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_shipment_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_is_direct_booking = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    shp_is_forward_registered = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    shp_booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_goods_description = table.Column<string>(type: "ntext", nullable: true),
                    shp_marks_nos = table.Column<string>(type: "ntext", nullable: true),
                    shp_goods_value = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    shp_goods_value_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_insurance_value = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    shp_insurance_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_packing_order = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_release_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_export_depot_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_import_depot_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_booking_party = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_tranship_agent_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_delivery_agent_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_a_rcv = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_etd = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_cargo_ready = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_est_pickup = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_est_delivery = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_client_requested_eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_freight_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_inco = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_additional_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_packing_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_actual_volume = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    shp_unit_of_volume = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_actual_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    shp_unit_of_weight = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_actual_chargeable = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    shp_volume_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    shp_volume_factor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_total_package_count = table.Column<int>(type: "int", nullable: true),
                    shp_outer_packs = table.Column<int>(type: "int", nullable: true),
                    shp_pack_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_shipped_on_board = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_shipped_on_board_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_hbl_container_pack_mode_override = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_warehouse_location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_coload_master_shipment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_split_switch_shipment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_is_split_shipment = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    shp_one_time_quote = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_origin = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_place_of_receipt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_place_of_delivery = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_load_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_discharge_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_carrier_contract_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_preferred_carrier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_booking_allocation_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_container_load_plan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_company_tariff_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_supplier_booking = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_gateway_service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_delivery_due_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shp_transit_time = table.Column<int>(type: "int", nullable: true),
                    shp_transit_time_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("shp_shipment_pk", x => x.Id);
                },
                comment: "shipment");

            migrationBuilder.CreateTable(
                name: "sys_branch",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    branch_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address3 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    postal_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    home_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    system_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    accounting_group_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_branch_pk", x => x.Id);
                },
                comment: "Branch");

            migrationBuilder.CreateTable(
                name: "sys_company",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    business_reg_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    business_reg_no2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    customs_registration_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address3 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    postal_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_gst_registered = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_gst_cash_basis = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_withholding_tax = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_withholding_tax_cash_basis = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    home_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_company_pk", x => x.Id);
                },
                comment: "Company");

            migrationBuilder.CreateTable(
                name: "sys_dept",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    desc = table.Column<string>(type: "ntext", nullable: true),
                    is_cost_center = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_dept_pk", x => x.Id);
                },
                comment: "Dept");

            migrationBuilder.CreateTable(
                name: "sys_user",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    can_login = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    is_admin = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    short_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ui_language = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    login_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    password_hash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    full_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    gender = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    work_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    work_extension = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mobile_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    employment_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    departure_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    user_signature = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    profile_photo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    broker_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_password_change_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    password_never_expire = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    next_review_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    home_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    home_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_logon_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_logon_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_logon_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_robot = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_sales_rep = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    commission_basis = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_two_factor_authentication_enabled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_user_pk", x => x.Id);
                },
                comment: "User");

            migrationBuilder.CreateTable(
                name: "tth_transaction_header",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    tth_consolidated_invoice_ref = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_job_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_ledger = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_sub_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_desc = table.Column<string>(type: "ntext", nullable: true),
                    tth_invoice_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_due_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_invoice_amount = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_gst_amount = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_withholding_tax = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_ts_total = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_home_total = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_ts_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_exchange_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_age_period = table.Column<int>(type: "int", nullable: true),
                    tth_post_period = table.Column<int>(type: "int", nullable: true),
                    tth_post_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_category = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_payment_method = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_receipt_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_cash_basis_gst_indicator = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_cash_basis_gst_realised_to_gl = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_cheque_drawer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_drawer_bank = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_drawer_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_invoice_approved = table.Column<int>(type: "int", nullable: true),
                    tth_fully_paid_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_invoice_printed = table.Column<int>(type: "int", nullable: true),
                    tth_is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    tth_date_cleared_in_cashbook = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_not_allocated = table.Column<int>(type: "int", nullable: true),
                    tth_outstanding_amount = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_ts_outstanding_amount = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_posted_to_eft = table.Column<int>(type: "int", nullable: true),
                    tth_post_to_gl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_receipt_batch_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_transaction_created_by_matching = table.Column<int>(type: "int", nullable: true),
                    tth_invoice_term = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_invoice_term_days = table.Column<int>(type: "int", nullable: true),
                    tth_requisition_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_requisition_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_number_of_supporting_documents = table.Column<int>(type: "int", nullable: true),
                    tth_posted_internal = table.Column<int>(type: "int", nullable: true),
                    tth_bank = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_billing_party = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_invoice_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_invoice_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_job = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_ag = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_transaction_belongs_to_group = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_invoice_statement = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_agreed_payment_method = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_compliance_document_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_audited_by = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_approved_by = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_invoice_payment_reference_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_local_tax_amount_other_taxes = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_os_tax_amount_other_taxes = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_document_received_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_match_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_match_status_reason_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_original_invoice_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_original_transaction_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_xd_compliance_book = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_gb_tax_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_government_allocated_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_ctth_cash_advance_request_header = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_is_os_outstanding_amount_applicable = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    tth_override_exchange_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    tth_create_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_create_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("tth_transaction_header_pk", x => x.Id);
                },
                comment: "TransactionHeader");

            migrationBuilder.CreateTable(
                name: "ttl_transaction_lines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    ttl_is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ttl_line_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_sequence = table.Column<int>(type: "int", nullable: true),
                    ttl_desc = table.Column<string>(type: "ntext", nullable: true),
                    ttl_gstvat = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_gstvat_basis = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_a9_vat_class = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_aw = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_withholding_tax = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_unit_qty = table.Column<int>(type: "int", nullable: true),
                    ttl_unit_price = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_ts_unit_price = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_ts_amount = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_ts_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_home_amount = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_home_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_exchange_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_input_gstvat_recoverable = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_post_period = table.Column<int>(type: "int", nullable: true),
                    ttl_post_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_post_to_gl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_reverse_period = table.Column<int>(type: "int", nullable: true),
                    ttl_reverse_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_reverse_to_gl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_prevent_invoice_print_grouping = table.Column<int>(type: "int", nullable: true),
                    ttl_is_final_charge = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ttl_rev_recognition_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_at = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_tth = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_job = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_ag = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_billing_party = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_ag_percent_of = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_percentage_of_period = table.Column<int>(type: "int", nullable: true),
                    ttl_govt_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_gstvat_extra = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_tax_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_tax_extra_rate_denominator = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_tax_extra_rate_numerator = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_tax_rate_denominator = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_tax_rate_numerator = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    ttl_jbb = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_place_of_supply = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_place_of_supply_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_supply_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_gb_tax_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ttl_transaction_lines_pk", x => x.Id);
                },
                comment: "TransactionLines");

            migrationBuilder.CreateIndex(
                name: "add_job_address_idx",
                table: "add_job_address",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "con_consol_idx",
                table: "con_consol",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "csl_con_ship_idx",
                table: "csl_con_ship",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "ctr_container_idx",
                table: "ctr_container",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "jch_job_charge_idx",
                table: "jch_job_charge",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "job_job_idx",
                table: "job_job",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "org_address_idx",
                table: "org_address",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "org_contact_idx",
                table: "org_contact",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "org_detail_idx",
                table: "org_detail",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "org_header_idx",
                table: "org_header",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "pac_job_packing_idx",
                table: "pac_job_packing",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "shp_shipment_idx",
                table: "shp_shipment",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "sys_branch_idx",
                table: "sys_branch",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "sys_company_idx",
                table: "sys_company",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "sys_dept_idx",
                table: "sys_dept",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "sys_user_idx",
                table: "sys_user",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "tth_transaction_header_idx",
                table: "tth_transaction_header",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "ttl_transaction_lines_idx",
                table: "ttl_transaction_lines",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "add_job_address");

            migrationBuilder.DropTable(
                name: "con_consol");

            migrationBuilder.DropTable(
                name: "csl_con_ship");

            migrationBuilder.DropTable(
                name: "ctr_container");

            migrationBuilder.DropTable(
                name: "jch_job_charge");

            migrationBuilder.DropTable(
                name: "job_job");

            migrationBuilder.DropTable(
                name: "org_address");

            migrationBuilder.DropTable(
                name: "org_contact");

            migrationBuilder.DropTable(
                name: "org_detail");

            migrationBuilder.DropTable(
                name: "org_header");

            migrationBuilder.DropTable(
                name: "pac_job_packing");

            migrationBuilder.DropTable(
                name: "shp_shipment");

            migrationBuilder.DropTable(
                name: "sys_branch");

            migrationBuilder.DropTable(
                name: "sys_company");

            migrationBuilder.DropTable(
                name: "sys_dept");

            migrationBuilder.DropTable(
                name: "sys_user");

            migrationBuilder.DropTable(
                name: "tth_transaction_header");

            migrationBuilder.DropTable(
                name: "ttl_transaction_lines");

            migrationBuilder.DropSequence(
                name: "seq_s");
        }
    }
}
