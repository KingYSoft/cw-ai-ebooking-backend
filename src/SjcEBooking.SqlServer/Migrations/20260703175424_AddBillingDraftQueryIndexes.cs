using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddBillingDraftQueryIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ttl_temp_lines_job_dept_draft",
                table: "ttl_temp_lines",
                columns: new[] { "ttl_job", "ttl_department", "ttl_line_type", "ttl_tth", "ttl_post_date", "Id" })
                .Annotation("SqlServer:Include", new[] { "ttl_temp_number", "ttl_consolidated_invoice_ref", "ttl_is_cancelled" });

            migrationBuilder.CreateIndex(
                name: "IX_tth_transaction_header_job_dept_ledger",
                table: "tth_transaction_header",
                columns: new[] { "tth_job", "tth_department", "tth_ledger", "Id" })
                .Annotation("SqlServer:Include", new[] { "pk", "tth_is_cancelled", "tth_number", "tth_consolidated_invoice_ref" });

            migrationBuilder.CreateIndex(
                name: "IX_job_job_shp_department_active",
                table: "job_job",
                columns: new[] { "job_parent_table_code", "job_parent_id", "job_department", "job_is_active" })
                .Annotation("SqlServer:Include", new[] { "pk" });

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_tth_cancelled",
                table: "baiwang_invoice",
                columns: new[] { "tth_pk", "is_cancelled" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ttl_temp_lines_job_dept_draft",
                table: "ttl_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_tth_transaction_header_job_dept_ledger",
                table: "tth_transaction_header");

            migrationBuilder.DropIndex(
                name: "IX_job_job_shp_department_active",
                table: "job_job");

            migrationBuilder.DropIndex(
                name: "IX_baiwang_invoice_tth_cancelled",
                table: "baiwang_invoice");
        }
    }
}
