using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddVoidInvoiceResultEmailIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_tth_transaction_header_void_result_crd",
                table: "tth_transaction_header",
                columns: new[] { "tth_reference", "tth_type", "tth_is_cancelled", "Id" })
                .Annotation("SqlServer:Include", new[] { "tth_number", "tth_ledger" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tth_transaction_header_void_result_crd",
                table: "tth_transaction_header");
        }
    }
}
