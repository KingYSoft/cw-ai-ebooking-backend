using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init192 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "container_type",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "seal_number",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tare_weight",
                table: "whs_outbound",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "container_type",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "seal_number",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "tare_weight",
                table: "whs_outbound");
        }
    }
}
