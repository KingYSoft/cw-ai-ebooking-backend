using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init97 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "jch_cost_home_invoice_amount",
                table: "jch_job_charge",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "jch_cost_invoice_currency",
                table: "jch_job_charge",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "jch_cost_invoice_exchange",
                table: "jch_job_charge",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "jch_cost_home_invoice_amount",
                table: "jch_job_charge");

            migrationBuilder.DropColumn(
                name: "jch_cost_invoice_currency",
                table: "jch_job_charge");

            migrationBuilder.DropColumn(
                name: "jch_cost_invoice_exchange",
                table: "jch_job_charge");
        }
    }
}
