using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "ttl_transaction_lines",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "tth_transaction_header",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_user",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_dept",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_company",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_branch",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "shp_shipment",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "service_level",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "rl_port_code",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "package_type",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "pac_job_packing",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_header",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_detail",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_contact",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_address",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "job_job",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "jch_job_charge",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "currency",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "ctr_container",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "csl_con_ship",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "con_consol",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "add_job_address",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.CreateTable(
                name: "atd_mapping_port_code",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(max)", nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    port_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mapping_port_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("atd_mapping_port_code_pk", x => x.Id);
                },
                comment: "atd mapping port code");

            migrationBuilder.CreateTable(
                name: "po_head",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1 = active"),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    po_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    po_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_priority = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_released = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    origin_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    origin_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    destination_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    destination_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    loading_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    loading_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    discharge_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    discharge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ex_required_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    instore_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    booking_confirm_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipment_start = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipment_end = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    incoterm = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transport_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    container_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    outer_packs = table.Column<int>(type: "int", nullable: true),
                    outer_packs_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    total_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    weight_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    total_volume = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    volume_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_country_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_external_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seller_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seller_address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seller_address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seller_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seller_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seller_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seller_country_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seller_country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seller_external_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("po_head_pk", x => x.Id);
                },
                comment: "po head");

            migrationBuilder.CreateTable(
                name: "po_line",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    po_head_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, comment: "po head pk"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    line_number = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "line number"),
                    product_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    product_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    line_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    hs_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ordered_qty = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    expected_qty = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    booked_qty = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    packed_qty = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    qty_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    inner_pack = table.Column<int>(type: "int", nullable: true),
                    item_price = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    line_price = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    weight_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    volume = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    volume_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    width = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    height = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    length = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    required_exworks_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    required_instore_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ship_start_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ship_end_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    early_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    late_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    line_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sub_line_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_priority_line = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    additional_info = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    special_instruction = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    additional_terms = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    incoterm = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    confirm_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("po_line_pk", x => x.Id);
                },
                comment: "po line");

            migrationBuilder.CreateTable(
                name: "po_sub_line",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    po_head_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    po_line_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    unit_price = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bulk_qual = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    style_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    hs_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    quota_cate = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seq_number = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "seq"),
                    relation_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    qty = table.Column<int>(type: "int", nullable: true),
                    uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    product_qual = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    size_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dest_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    char_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    size_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("po_sub_line_pk", x => x.Id);
                },
                comment: "po sub line");

            migrationBuilder.CreateTable(
                name: "tak_ship_business",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    shop_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mmsi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    imo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    flag_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    flag_name_cn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ship_manager = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ship_builder = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    new_crawl_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    track_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    etd = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    end_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("tak_ship_business_pk", x => x.Id);
                },
                comment: "ship business");

            migrationBuilder.CreateTable(
                name: "tak_ship_business_details",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    tak_ship_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, comment: "TAK_SHIP_BUSINESS PK"),
                    start_port_initial_draught = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_port_restart_draught = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_port_cn_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_port_country_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_port_country_cn_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_time = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    end_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    end_port_cn_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    end_port_country_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    end_port_country_cn_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    end_time = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    time_long = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    time_speed_array = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    max_speed = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    medium_speed = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    voyage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    time_array = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    speed_array = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    eta_flag = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_port_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    end_port_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    start_port_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    end_port_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    draught = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("tak_ship_business_details_pk", x => x.Id);
                },
                comment: "ship business details");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "atd_mapping_port_code");

            migrationBuilder.DropTable(
                name: "po_head");

            migrationBuilder.DropTable(
                name: "po_line");

            migrationBuilder.DropTable(
                name: "po_sub_line");

            migrationBuilder.DropTable(
                name: "tak_ship_business");

            migrationBuilder.DropTable(
                name: "tak_ship_business_details");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "ttl_transaction_lines",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "tth_transaction_header",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_user",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_dept",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_company",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "sys_branch",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "shp_shipment",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "service_level",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "rl_port_code",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "package_type",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "pac_job_packing",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_header",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_detail",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_contact",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "org_address",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "job_job",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "jch_job_charge",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "currency",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "ctr_container",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "csl_con_ship",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "con_consol",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "add_job_address",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");
        }
    }
}
