using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init233 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "tth_matching_date",
                table: "ttl_transaction_lines",
                newName: "ttl_matching_date");

            migrationBuilder.AddColumn<string>(
                name: "ttl_account_period",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_account_period",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "language",
                table: "sys_dept",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "shp_carrier_line",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "carrier service line",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_receiving_agent_code",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_receiving_agent_code",
                table: "ebooking_bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_receiving_agent_code",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ttl_account_period",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "tth_account_period",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "language",
                table: "sys_dept");

            migrationBuilder.DropColumn(
                name: "shp_receiving_agent_code",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "bkg_receiving_agent_code",
                table: "ebooking_bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_receiving_agent_code",
                table: "bkg_booking");

            migrationBuilder.RenameColumn(
                name: "ttl_matching_date",
                table: "ttl_transaction_lines",
                newName: "tth_matching_date");

            migrationBuilder.AlterColumn<string>(
                name: "shp_carrier_line",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "carrier service line");
        }
    }
}
