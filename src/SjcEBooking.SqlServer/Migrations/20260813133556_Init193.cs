using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init193 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "factory_short_code",
                table: "whs_order_address",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "factory_short_code",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "factory_short_code",
                table: "ebooking_whs_order_address",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "factory_short_code",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "factory_short_code",
                table: "whs_order_address");

            migrationBuilder.DropColumn(
                name: "factory_short_code",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "factory_short_code",
                table: "ebooking_whs_order_address");

            migrationBuilder.DropColumn(
                name: "factory_short_code",
                table: "ebooking_whs_order");
        }
    }
}
