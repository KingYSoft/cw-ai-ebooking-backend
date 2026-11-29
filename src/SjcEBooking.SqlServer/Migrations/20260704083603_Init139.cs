using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init139 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "sys_outbound_number",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_market_pk",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sys_load_plan_no",
                table: "whs_load_plan",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "hold_qty",
                table: "whs_inventory",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sys_receipt_number",
                table: "whs_inbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "whs_inbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "sys_outbound_number",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "wso_market_pk",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "sys_load_plan_no",
                table: "whs_load_plan");

            migrationBuilder.DropColumn(
                name: "hold_qty",
                table: "whs_inventory");

            migrationBuilder.DropColumn(
                name: "sys_receipt_number",
                table: "whs_inbound");

            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "whs_inbound");
        }
    }
}
