using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init153 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "whs_market",
                table: "whs_outbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market_pk",
                table: "whs_outbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market_pk",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market",
                table: "whs_load_plan_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market_pk",
                table: "whs_load_plan_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market",
                table: "whs_load_plan",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market_pk",
                table: "whs_load_plan",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market",
                table: "whs_inbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market_pk",
                table: "whs_inbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "whs_no_of_pieces",
                table: "whs_inbound_item",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "whs_market",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "whs_market_pk",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "whs_market",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "whs_market_pk",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "whs_market",
                table: "whs_load_plan_item");

            migrationBuilder.DropColumn(
                name: "whs_market_pk",
                table: "whs_load_plan_item");

            migrationBuilder.DropColumn(
                name: "whs_market",
                table: "whs_load_plan");

            migrationBuilder.DropColumn(
                name: "whs_market_pk",
                table: "whs_load_plan");

            migrationBuilder.DropColumn(
                name: "whs_market",
                table: "whs_inbound_item");

            migrationBuilder.DropColumn(
                name: "whs_market_pk",
                table: "whs_inbound_item");

            migrationBuilder.DropColumn(
                name: "whs_no_of_pieces",
                table: "whs_inbound_item");
        }
    }
}
