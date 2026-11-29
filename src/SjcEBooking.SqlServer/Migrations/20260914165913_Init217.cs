using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init217 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "shp_agent_ref",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "bkg_agent_ref",
                table: "ebooking_bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_agent_ref",
                table: "bkg_booking");

            migrationBuilder.AddColumn<string>(
                name: "shp_agent_system_no",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "cargowise booking number");

            migrationBuilder.AddColumn<string>(
                name: "bkg_agent_system_no",
                table: "ebooking_bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "cargowise booking number");

            migrationBuilder.AlterColumn<string>(
                name: "con_agents_reference",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "agents reference number",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_agent_system_no",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "Cargowise consol number");

            migrationBuilder.AddColumn<string>(
                name: "bkg_agent_system_no",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "cargowise booking number");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "shp_agent_system_no",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "bkg_agent_system_no",
                table: "ebooking_bkg_booking");

            migrationBuilder.DropColumn(
                name: "con_agent_system_no",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "bkg_agent_system_no",
                table: "bkg_booking");

            migrationBuilder.AddColumn<string>(
                name: "shp_agent_ref",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_agent_ref",
                table: "ebooking_bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "con_agents_reference",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "agents reference number");

            migrationBuilder.AddColumn<string>(
                name: "bkg_agent_ref",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
