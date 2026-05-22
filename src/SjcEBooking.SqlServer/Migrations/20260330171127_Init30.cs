using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init30 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "vessel_list",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "vessel_list",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "ttl_temp_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "ttl_temp_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "tak_ship_business_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "tak_ship_business_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "tak_ship_business",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "tak_ship_business",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "sys_group",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "sys_group",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "sys_dept",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "sys_dept",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "sys_company_announcement",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "sys_company_announcement",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "sys_company",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "sys_company",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "sys_branch",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "sys_branch",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "shipping_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "shipping_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "service_level",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "service_level",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "pub_holiday",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "pub_holiday",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "po_sub_line",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "po_sub_line",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "po_line",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "po_line",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "po_head",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "po_head",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "pdf_template_version",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "pdf_template_version",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "pdf_template",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "pdf_template",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "package_type",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "package_type",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "pac_job_packing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "pac_job_packing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "org_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "org_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "org_detail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "org_detail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "org_contact",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "org_contact",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "org_address",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "org_address",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "job_po",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "job_po",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "job_notes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "job_notes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "job_logs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "job_logs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "job_job",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "job_job",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "job_event_task",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "job_event_task",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "job_event_status",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "job_event_status",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "jch_job_charge",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "jch_job_charge",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "fav_menu",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "fav_menu",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "dsn_notice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "dsn_notice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "is_active",
                table: "dic_charge_code",
                type: "int",
                nullable: false,
                defaultValue: 1,
                comment: "1 = active",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldDefaultValue: "Y");

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "dic_charge_code",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "dic_charge_code",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "system_company",
                table: "dic_charge_code",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "currency",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "currency",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "container_type",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "container_type",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "conf_notice_trigger",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "conf_notice_trigger",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "commodity",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "commodity",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "bank",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "bank",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "airlines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "airlines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "add_job_address",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "add_job_address",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "country",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1 = active"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_system = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1 = System"),
                    desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    country_dialing_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address_formatting_rule = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    postcode_validation_rule = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    state_province_validation_rule = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    rx_nk_local_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    rx_nk_air_waybill_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    iso_alpha3_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("country_pk", x => x.Id);
                },
                comment: "country");

            migrationBuilder.CreateTable(
                name: "routing",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    routing_is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1=active, 0=inactive"),
                    routing_transport_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_leg_order = table.Column<int>(type: "int", maxLength: 200, nullable: false, defaultValue: 0),
                    routing_transport_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_vessel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_voyage_flight = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_load_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_discharge_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_etd = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_atd = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_ata = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_carrier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    routing_parent_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "Parent Type"),
                    routing_parent_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "Parent PK"),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("routing_pk", x => x.Id);
                },
                comment: "routing");

            migrationBuilder.CreateIndex(
                name: "IX_country_is_active",
                table: "country",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_country_pk",
                table: "country",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_routing_pk",
                table: "routing",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_routing_routing_is_active",
                table: "routing",
                column: "routing_is_active");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "country");

            migrationBuilder.DropTable(
                name: "routing");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "vessel_list");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "vessel_list");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "ttl_temp_lines");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "ttl_temp_lines");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "tak_ship_business_details");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "tak_ship_business_details");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "tak_ship_business");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "tak_ship_business");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "sys_user");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "sys_user");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "sys_group");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "sys_group");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "sys_dept");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "sys_dept");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "sys_company_announcement");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "sys_company_announcement");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "sys_company");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "sys_company");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "sys_branch");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "sys_branch");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "shipping_lines");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "shipping_lines");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "service_level");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "service_level");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "pub_holiday");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "pub_holiday");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "po_sub_line");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "po_sub_line");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "po_line");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "po_line");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "po_head");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "po_head");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "pdf_template_version");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "pdf_template_version");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "pdf_template");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "pdf_template");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "package_type");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "package_type");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "pac_job_packing");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "pac_job_packing");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "org_detail");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "org_detail");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "org_contact");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "org_contact");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "org_address");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "org_address");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "job_po");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "job_po");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "job_notes");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "job_notes");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "job_logs");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "job_logs");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "job_job");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "job_job");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "job_event_task");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "job_event_task");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "job_event_status");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "job_event_status");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "jch_job_charge");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "jch_job_charge");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "fav_menu");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "fav_menu");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "dsn_notice");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "dsn_notice");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "system_company",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "currency");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "currency");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "container_type");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "container_type");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "conf_notice_trigger");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "conf_notice_trigger");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "commodity");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "commodity");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "bank");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "bank");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "airlines");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "airlines");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "add_job_address");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "add_job_address");

            migrationBuilder.AlterColumn<string>(
                name: "is_active",
                table: "dic_charge_code",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                defaultValue: "Y",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1,
                oldComment: "1 = active");
        }
    }
}
