using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init231 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ttl_invoice_number",
                table: "whs_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_invoice_type",
                table: "whs_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_line_type",
                table: "whs_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_invoice_number",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_invoice_type",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_line_type",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_job_e_docs_invoice_lookup",
                table: "job_e_docs",
                columns: new[] { "ttl_invoice_type", "ttl_line_type", "ttl_invoice_number", "department_pk", "branch_pk" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_job_e_docs_invoice_lookup",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "ttl_invoice_number",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "ttl_invoice_type",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "ttl_line_type",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "ttl_invoice_number",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "ttl_invoice_type",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "ttl_line_type",
                table: "job_e_docs");
        }
    }
}
