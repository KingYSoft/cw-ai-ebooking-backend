using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init73 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "shp_actual_chargeable_unit",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_volume_weight_unit",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_actual_chargeable_unit",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_volume_weight_unit",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "shp_actual_chargeable_unit",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_volume_weight_unit",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "bkg_actual_chargeable_unit",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_volume_weight_unit",
                table: "bkg_booking");
        }
    }
}
