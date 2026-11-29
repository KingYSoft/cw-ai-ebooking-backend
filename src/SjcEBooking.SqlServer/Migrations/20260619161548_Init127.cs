using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init127 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "branch_pk",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_pk",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "department_pk",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "department_pk",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "branch_pk",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "company_pk",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "department_pk",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "department_pk",
                table: "baiwang_invoice");
        }
    }
}
