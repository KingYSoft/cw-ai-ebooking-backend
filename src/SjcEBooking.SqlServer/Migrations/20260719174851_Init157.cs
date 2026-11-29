using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init157 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "container_number",
                table: "whs_outbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "factory_name",
                table: "whs_outbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "outbound_date",
                table: "whs_outbound_item",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "container_number",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "outbound_date",
                table: "whs_outbound",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "carton_quantity",
                table: "whs_load_plan_item",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "invoice_number",
                table: "whs_load_plan_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "packing_list_number",
                table: "whs_load_plan_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "special_instruction",
                table: "whs_load_plan",
                type: "ntext",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "whs_carrier_so",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    carrier_so_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    booking_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    carrier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipping_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    container_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    container_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seal_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    vessel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    voyage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_load = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_load_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_discharge = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_discharge_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    final_destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    final_destination_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    etd = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    cy_cut_off = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    si_cut_off = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    vgm_cut_off = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_market_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_market = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    factory_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    forwarder = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    source_file_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    source_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    external_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    import_batch_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    raw_json = table.Column<string>(type: "ntext", nullable: true),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_carrier_so_pk", x => x.Id);
                },
                comment: "carrier so");

            migrationBuilder.CreateTable(
                name: "whs_carrier_so_item",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    carrier_so_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    line_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    cargo_description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    quantity = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    carton_quantity = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    gross_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    net_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    weight_uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    cbm = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    volume_uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    package_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    hs_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    invoice_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    packing_list_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipping_mark = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    factory_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_market_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_market = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    raw_json = table.Column<string>(type: "ntext", nullable: true),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_carrier_so_item_pk", x => x.Id);
                },
                comment: "carrier so item");

            migrationBuilder.CreateTable(
                name: "whs_carrier_so_mapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    whs_order_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    carrier_so_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_carrier_so_mapping_pk", x => x.Id);
                },
                comment: "carrier so mapping");

            migrationBuilder.CreateIndex(
                name: "IX_whs_carrier_so_pk",
                table: "whs_carrier_so",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_carrier_so_item_pk",
                table: "whs_carrier_so_item",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_carrier_so_mapping_carrier_so_pk",
                table: "whs_carrier_so_mapping",
                column: "carrier_so_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_carrier_so_mapping_pk",
                table: "whs_carrier_so_mapping",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_carrier_so_mapping_whs_order_pk",
                table: "whs_carrier_so_mapping",
                column: "whs_order_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_carrier_so");

            migrationBuilder.DropTable(
                name: "whs_carrier_so_item");

            migrationBuilder.DropTable(
                name: "whs_carrier_so_mapping");

            migrationBuilder.DropColumn(
                name: "container_number",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "factory_name",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "outbound_date",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "container_number",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "outbound_date",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "carton_quantity",
                table: "whs_load_plan_item");

            migrationBuilder.DropColumn(
                name: "invoice_number",
                table: "whs_load_plan_item");

            migrationBuilder.DropColumn(
                name: "packing_list_number",
                table: "whs_load_plan_item");

            migrationBuilder.DropColumn(
                name: "special_instruction",
                table: "whs_load_plan");
        }
    }
}
