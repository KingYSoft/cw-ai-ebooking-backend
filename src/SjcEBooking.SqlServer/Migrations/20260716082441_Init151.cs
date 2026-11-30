using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init151 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "wso_intended_vessel",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tare_weight",
                table: "whs_load_plan",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "temp_line_pk",
                table: "ttl_transaction_lines",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "wso_intended_vessel",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "tare_weight",
                table: "whs_load_plan");

            migrationBuilder.DropColumn(
                name: "temp_line_pk",
                table: "ttl_transaction_lines");
        }
    }
}
