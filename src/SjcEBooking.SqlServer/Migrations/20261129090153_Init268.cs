using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init268 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "bkg_is_deactive",
                table: "ebooking_bkg_booking",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_bkg_booking_bkg_is_deactive",
                table: "ebooking_bkg_booking",
                column: "bkg_is_deactive");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ebooking_bkg_booking_bkg_is_deactive",
                table: "ebooking_bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_is_deactive",
                table: "ebooking_bkg_booking");
        }
    }
}
