using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init161 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "container",
                table: "whs_order_container",
                newName: "seal_number");

            migrationBuilder.AddColumn<string>(
                name: "container_number",
                table: "whs_order_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "container_type",
                table: "whs_order_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_code",
                table: "whs_market_party",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "container_number",
                table: "whs_order_container");

            migrationBuilder.DropColumn(
                name: "container_type",
                table: "whs_order_container");

            migrationBuilder.DropColumn(
                name: "company_code",
                table: "whs_market_party");

            migrationBuilder.RenameColumn(
                name: "seal_number",
                table: "whs_order_container",
                newName: "container");
        }
    }
}
