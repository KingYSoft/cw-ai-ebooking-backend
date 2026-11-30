using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init103 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "LastModifierUserId",
                table: "vat_charge_mapping",
                type: "bigint",
                nullable: true,
                comment: "LastModifier User",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "vat_charge_mapping",
                type: "datetime2",
                nullable: true,
                comment: "Last Modification Time",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "whs_inbound",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    entry_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    goods_receipt_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    truck_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    factory_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    purchase_order = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    customs_declaration_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    agent_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_inbound_pk", x => x.Id);
                },
                comment: "whs inbound");

            migrationBuilder.CreateTable(
                name: "whs_inbound_item",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    quantity = table.Column<int>(type: "int", nullable: true),
                    uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    actual_cbm = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    planned_cbm = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    customs_declaration_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    parent_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_inbound_item_pk", x => x.Id);
                },
                comment: "whs inbound item");

            migrationBuilder.CreateIndex(
                name: "IX_whs_inbound_pk",
                table: "whs_inbound",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_inbound_item_parent_id_parent_table",
                table: "whs_inbound_item",
                columns: new[] { "parent_id", "parent_table" });

            migrationBuilder.CreateIndex(
                name: "IX_whs_inbound_item_pk",
                table: "whs_inbound_item",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_inbound");

            migrationBuilder.DropTable(
                name: "whs_inbound_item");

            migrationBuilder.AlterColumn<long>(
                name: "LastModifierUserId",
                table: "vat_charge_mapping",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "LastModifier User");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "vat_charge_mapping",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "Last Modification Time");
        }
    }
}
