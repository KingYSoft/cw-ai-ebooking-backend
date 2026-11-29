using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init179 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "whs_load_plan",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "whs_inbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "whs_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "whs_carrier_so",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "whs_market");

            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "whs_load_plan");

            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "whs_inbound_item");

            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "whs_carrier_so");
        }
    }
}
