using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init84 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "shp_preferred_carrier_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_carrier_name",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_preferred_carrier_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "shp_preferred_carrier_name",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "con_carrier_name",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "bkg_preferred_carrier_name",
                table: "bkg_booking");
        }
    }
}
