using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init225 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "jch_periodic_type",
                table: "jch_con_charge",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "non_shipment_type",
                table: "jch_con_charge",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "non_shipment_type",
                table: "con_temp_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_periodic_type",
                table: "con_temp_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_remarks",
                table: "con_temp_lines",
                type: "ntext",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "jch_periodic_type",
                table: "jch_con_charge");

            migrationBuilder.DropColumn(
                name: "non_shipment_type",
                table: "jch_con_charge");

            migrationBuilder.DropColumn(
                name: "non_shipment_type",
                table: "con_temp_lines");

            migrationBuilder.DropColumn(
                name: "ttl_periodic_type",
                table: "con_temp_lines");

            migrationBuilder.DropColumn(
                name: "ttl_remarks",
                table: "con_temp_lines");
        }
    }
}
