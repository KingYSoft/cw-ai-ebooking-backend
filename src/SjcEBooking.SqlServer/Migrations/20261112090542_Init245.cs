using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init245 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "whs_laden_on_board_date",
                table: "whs_outbound",
                type: "datetime2",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_vessel",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_voyage",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_si_goods_desc",
                table: "whs_order",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_si_goods_desc",
                table: "ebooking_whs_order",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "whs_order_si_item",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    whs_si_parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_si_parent_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_si_market = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_si_invoice_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_si_packing_list_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_si_item_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_si_item_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    whs_si_package = table.Column<int>(type: "int", nullable: true),
                    whs_si_pieces = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    whs_si_gross_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    whs_si_net_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    whs_si_cbm = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    whs_si_is_palletization = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    whs_si_is_battery_included = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    whs_si_hs_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_order_si_item_pk", x => x.Id);
                },
                comment: "whs order si item");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_si_item_pk",
                table: "whs_order_si_item",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_si_item_whs_si_parent_table_whs_si_parent_id",
                table: "whs_order_si_item",
                columns: new[] { "whs_si_parent_table", "whs_si_parent_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_order_si_item");

            migrationBuilder.DropColumn(
                name: "whs_laden_on_board_date",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "whs_vessel",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "whs_voyage",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "wso_si_goods_desc",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "wso_si_goods_desc",
                table: "ebooking_whs_order");
        }
    }
}
