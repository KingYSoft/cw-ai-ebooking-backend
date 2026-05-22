using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init46 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "shp_hbl_container_pack_mode_override",
                table: "shp_shipment",
                newName: "shp_delivery_mode");

            migrationBuilder.RenameColumn(
                name: "bkg_hbl_container_pack_mode_override",
                table: "bkg_booking",
                newName: "bkg_delivery_model");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "shp_delivery_mode",
                table: "shp_shipment",
                newName: "shp_hbl_container_pack_mode_override");

            migrationBuilder.RenameColumn(
                name: "bkg_delivery_model",
                table: "bkg_booking",
                newName: "bkg_hbl_container_pack_mode_override");
        }
    }
}
