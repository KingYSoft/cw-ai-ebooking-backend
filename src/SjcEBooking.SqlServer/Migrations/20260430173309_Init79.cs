using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init79 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "con_place_of_delivery",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_place_of_delivery_name",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_place_of_receipt",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_place_of_receipt_name",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "con_place_of_delivery",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_place_of_delivery_name",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_place_of_receipt",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_place_of_receipt_name",
                table: "con_consol");
        }
    }
}
