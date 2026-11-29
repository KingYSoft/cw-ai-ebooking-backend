using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init89 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ttl_gstvat_tax_id",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_gstvat_tax_id",
                table: "ttl_temp_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_baiwang_serial_no",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "jch_at_cost_gst_rate_value",
                table: "jch_job_charge",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "jch_at_sell_gst_rate_value",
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
                name: "ttl_gstvat_tax_id",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_gstvat_tax_id",
                table: "ttl_temp_lines");

            migrationBuilder.DropColumn(
                name: "tth_baiwang_serial_no",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "jch_at_cost_gst_rate_value",
                table: "jch_job_charge");

            migrationBuilder.DropColumn(
                name: "jch_at_sell_gst_rate_value",
                table: "jch_job_charge");
        }
    }
}
