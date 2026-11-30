using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init144 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "whs_market",
                table: "whs_inventory_transaction",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market_pk",
                table: "whs_inventory_transaction",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market",
                table: "whs_inventory",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_market_pk",
                table: "whs_inventory",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "whs_market",
                table: "whs_inventory_transaction");

            migrationBuilder.DropColumn(
                name: "whs_market_pk",
                table: "whs_inventory_transaction");

            migrationBuilder.DropColumn(
                name: "whs_market",
                table: "whs_inventory");

            migrationBuilder.DropColumn(
                name: "whs_market_pk",
                table: "whs_inventory");
        }
    }
}
