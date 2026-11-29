using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddHomePassDueSummaryIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_tth_transaction_header_home_pass_due",
                table: "tth_transaction_header",
                columns: new[] { "tth_branch", "tth_type", "tth_ledger", "tth_fully_paid_date", "tth_due_date" })
                .Annotation("SqlServer:Include", new[] { "tth_home_total", "tth_is_cancelled" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tth_transaction_header_home_pass_due",
                table: "tth_transaction_header");
        }
    }
}
