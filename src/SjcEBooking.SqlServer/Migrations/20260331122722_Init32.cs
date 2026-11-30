using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init32 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "vgm_cut_off",
                table: "shp_shipment",
                newName: "shp_vgm_cut_off_date");

            migrationBuilder.RenameColumn(
                name: "so_confirm",
                table: "shp_shipment",
                newName: "shp_so_confirm_date");

            migrationBuilder.RenameColumn(
                name: "port_cargo_cut_off",
                table: "shp_shipment",
                newName: "shp_port_cargo_cut_off_date");

            migrationBuilder.RenameColumn(
                name: "doc_cut_off",
                table: "shp_shipment",
                newName: "shp_doc_cut_off_date");

            migrationBuilder.RenameColumn(
                name: "vgm_cut_off",
                table: "bkg_booking",
                newName: "bkg_vgm_cut_off_date");

            migrationBuilder.RenameColumn(
                name: "so_confirm",
                table: "bkg_booking",
                newName: "bkg_so_confirm_date");

            migrationBuilder.RenameColumn(
                name: "port_cargo_cut_off",
                table: "bkg_booking",
                newName: "bkg_port_cargo_cut_off_date");

            migrationBuilder.RenameColumn(
                name: "doc_cut_off",
                table: "bkg_booking",
                newName: "bkg_doc_cut_off_date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "shp_vgm_cut_off_date",
                table: "shp_shipment",
                newName: "vgm_cut_off");

            migrationBuilder.RenameColumn(
                name: "shp_so_confirm_date",
                table: "shp_shipment",
                newName: "so_confirm");

            migrationBuilder.RenameColumn(
                name: "shp_port_cargo_cut_off_date",
                table: "shp_shipment",
                newName: "port_cargo_cut_off");

            migrationBuilder.RenameColumn(
                name: "shp_doc_cut_off_date",
                table: "shp_shipment",
                newName: "doc_cut_off");

            migrationBuilder.RenameColumn(
                name: "bkg_vgm_cut_off_date",
                table: "bkg_booking",
                newName: "vgm_cut_off");

            migrationBuilder.RenameColumn(
                name: "bkg_so_confirm_date",
                table: "bkg_booking",
                newName: "so_confirm");

            migrationBuilder.RenameColumn(
                name: "bkg_port_cargo_cut_off_date",
                table: "bkg_booking",
                newName: "port_cargo_cut_off");

            migrationBuilder.RenameColumn(
                name: "bkg_doc_cut_off_date",
                table: "bkg_booking",
                newName: "doc_cut_off");
        }
    }
}
