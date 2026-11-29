using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init191 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_baiwang_consolidated_invoice_ref",
                table: "baiwang_invoice",
                column: "baiwang_consolidated_invoice_ref");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_baiwang_invoice_baiwang_consolidated_invoice_ref",
                table: "baiwang_invoice");
        }
    }
}
