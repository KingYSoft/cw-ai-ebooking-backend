using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init47 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "bkg_destination_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_discharge_port_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_load_port_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_origin_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_place_of_delivery_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_place_of_receipt_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bkg_destination_name",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_discharge_port_name",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_load_port_name",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_origin_name",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_place_of_delivery_name",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_place_of_receipt_name",
                table: "bkg_booking");
        }
    }
}
