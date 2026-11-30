using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init216 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "tth_transaction_date",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_agent_ref",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_agent_ref",
                table: "ebooking_bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_agent_ref",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tth_transaction_date",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "shp_agent_ref",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "bkg_agent_ref",
                table: "ebooking_bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_agent_ref",
                table: "bkg_booking");
        }
    }
}
