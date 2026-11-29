using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init173 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "non_shipment_type",
                table: "ttl_temp_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "non_shipment_type",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "non_shipment_type",
                table: "jch_job_charge",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "non_shipment_type",
                table: "ttl_temp_lines");

            migrationBuilder.DropColumn(
                name: "non_shipment_type",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "non_shipment_type",
                table: "jch_job_charge");
        }
    }
}
