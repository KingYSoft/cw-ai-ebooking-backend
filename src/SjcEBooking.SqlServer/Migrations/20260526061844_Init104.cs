using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init104 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_shp_shipment_CreationTime",
                table: "shp_shipment",
                column: "CreationTime");

            migrationBuilder.CreateIndex(
                name: "IX_shp_shipment_shp_eta",
                table: "shp_shipment",
                column: "shp_eta");

            migrationBuilder.CreateIndex(
                name: "IX_shp_shipment_shp_etd",
                table: "shp_shipment",
                column: "shp_etd");

            migrationBuilder.CreateIndex(
                name: "IX_shp_shipment_shp_is_cancelled_shp_is_forward_registered",
                table: "shp_shipment",
                columns: new[] { "shp_is_cancelled", "shp_is_forward_registered" });

            migrationBuilder.CreateIndex(
                name: "IX_bkg_booking_bkg_eta",
                table: "bkg_booking",
                column: "bkg_eta");

            migrationBuilder.CreateIndex(
                name: "IX_bkg_booking_bkg_etd",
                table: "bkg_booking",
                column: "bkg_etd");

            migrationBuilder.CreateIndex(
                name: "IX_bkg_booking_bkg_is_cancelled_bkg_is_forward_registered",
                table: "bkg_booking",
                columns: new[] { "bkg_is_cancelled", "bkg_is_forward_registered" });

            migrationBuilder.CreateIndex(
                name: "IX_bkg_booking_CreationTime",
                table: "bkg_booking",
                column: "CreationTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_shp_shipment_CreationTime",
                table: "shp_shipment");

            migrationBuilder.DropIndex(
                name: "IX_shp_shipment_shp_eta",
                table: "shp_shipment");

            migrationBuilder.DropIndex(
                name: "IX_shp_shipment_shp_etd",
                table: "shp_shipment");

            migrationBuilder.DropIndex(
                name: "IX_shp_shipment_shp_is_cancelled_shp_is_forward_registered",
                table: "shp_shipment");

            migrationBuilder.DropIndex(
                name: "IX_bkg_booking_bkg_eta",
                table: "bkg_booking");

            migrationBuilder.DropIndex(
                name: "IX_bkg_booking_bkg_etd",
                table: "bkg_booking");

            migrationBuilder.DropIndex(
                name: "IX_bkg_booking_bkg_is_cancelled_bkg_is_forward_registered",
                table: "bkg_booking");

            migrationBuilder.DropIndex(
                name: "IX_bkg_booking_CreationTime",
                table: "bkg_booking");
        }
    }
}
