using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init120 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "whs_load_plan",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    load_plan_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mattel_tp_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    outbound_job = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ship_plan_week = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    outbound_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    outbound_so = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    market = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    plant_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipping_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_discharge = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    market_destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    carrier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    container_size = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    abc_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    outbound_bl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    container_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seal_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    vessel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    voyage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    origin = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pol = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    etd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    pod = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    final_destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    eta = table.Column<DateTime>(type: "datetime2", nullable: true),
                    si_vgm_cut_off = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cy_cut_off = table.Column<DateTime>(type: "datetime2", nullable: true),
                    delivery_port = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    forwarder = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    factory_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    generated_outbound_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    generated_outbound_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_load_plan_pk", x => x.Id);
                },
                comment: "whs load plan");

            migrationBuilder.CreateTable(
                name: "whs_load_plan_item",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    load_plan_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    inbound_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    inbound_item_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    entry_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    goods_receipt_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    agent_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    factory_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    customs_declaration_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    plan_quantity = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    cbm = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    storage_days = table.Column<int>(type: "int", nullable: true),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_load_plan_item_pk", x => x.Id);
                },
                comment: "whs load plan item");

            migrationBuilder.CreateTable(
                name: "whs_market",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    market = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    plant_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipping_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_discharge = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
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
                    table.PrimaryKey("whs_market_pk", x => x.Id);
                },
                comment: "whs market");

            migrationBuilder.CreateIndex(
                name: "IX_whs_load_plan_pk",
                table: "whs_load_plan",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_load_plan_item_inbound_item_pk",
                table: "whs_load_plan_item",
                column: "inbound_item_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_load_plan_item_inbound_pk",
                table: "whs_load_plan_item",
                column: "inbound_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_load_plan_item_load_plan_pk",
                table: "whs_load_plan_item",
                column: "load_plan_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_load_plan_item_pk",
                table: "whs_load_plan_item",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_market_is_active",
                table: "whs_market",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_whs_market_pk",
                table: "whs_market",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_load_plan");

            migrationBuilder.DropTable(
                name: "whs_load_plan_item");

            migrationBuilder.DropTable(
                name: "whs_market");
        }
    }
}
