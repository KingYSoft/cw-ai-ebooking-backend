using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init118 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "whs_inbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "inv_end_place",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "inv_goods_name",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "inv_start_place",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "inv_transport_no",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "inv_transport_type",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "status",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "status",
                table: "whs_inbound");

            migrationBuilder.DropColumn(
                name: "inv_end_place",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "inv_goods_name",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "inv_start_place",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "inv_transport_no",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "inv_transport_type",
                table: "baiwang_invoice");
        }
    }
}
