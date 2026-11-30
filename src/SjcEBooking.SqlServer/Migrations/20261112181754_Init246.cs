using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init246 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ttl_transaction_lines_billing_report",
                table: "ttl_transaction_lines",
                columns: new[] { "ttl_tth", "ttl_is_cancelled", "ttl_sequence", "pk" })
                .Annotation("SqlServer:Include", new[] { "ttl_job", "ttl_charge_code", "ttl_home_amount" });

            migrationBuilder.CreateIndex(
                name: "IX_tth_transaction_header_billing_report",
                table: "tth_transaction_header",
                columns: new[] { "tth_department", "tth_is_cancelled", "tth_ledger", "tth_invoice_date", "pk" })
                .Annotation("SqlServer:Include", new[] { "tth_job", "tth_branch", "tth_billing_party", "tth_number", "tth_invoice_currency", "tth_ts_currency", "create_user" });

            migrationBuilder.CreateIndex(
                name: "IX_tth_transaction_header_tth_tax_invoice_number",
                table: "tth_transaction_header",
                column: "tth_tax_invoice_number");

            migrationBuilder.CreateIndex(
                name: "IX_job_e_docs_ref_no",
                table: "job_e_docs",
                column: "ref_no");

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_profit_report",
                table: "con_temp_lines",
                columns: new[] { "ttl_job", "ttl_department", "ttl_is_cancelled", "ttl_line_type", "ttl_tth" })
                .Annotation("SqlServer:Include", new[] { "job_charge_pk", "ttl_home_amount" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ttl_transaction_lines_billing_report",
                table: "ttl_transaction_lines");

            migrationBuilder.DropIndex(
                name: "IX_tth_transaction_header_billing_report",
                table: "tth_transaction_header");

            migrationBuilder.DropIndex(
                name: "IX_tth_transaction_header_tth_tax_invoice_number",
                table: "tth_transaction_header");

            migrationBuilder.DropIndex(
                name: "IX_job_e_docs_ref_no",
                table: "job_e_docs");

            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_profit_report",
                table: "con_temp_lines");
        }
    }
}
