using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init123 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "is_transport_inv",
                table: "baiwang_invoice",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_is_red_invoice",
                table: "baiwang_invoice",
                column: "is_red_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_is_transport_inv",
                table: "baiwang_invoice",
                column: "is_transport_inv");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_baiwang_invoice_is_red_invoice",
                table: "baiwang_invoice");

            migrationBuilder.DropIndex(
                name: "IX_baiwang_invoice_is_transport_inv",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "is_transport_inv",
                table: "baiwang_invoice");
        }
    }
}
