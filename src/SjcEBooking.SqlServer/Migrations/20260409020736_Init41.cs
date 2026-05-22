using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init41 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "shp_empty_pickup",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_gate_in",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "shp_vgm_weight",
                table: "shp_shipment",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_vgm_weight_unit",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "shp_empty_pickup",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_gate_in",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_vgm_weight",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_vgm_weight_unit",
                table: "shp_shipment");
        }
    }
}
