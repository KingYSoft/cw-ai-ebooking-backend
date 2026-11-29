using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init78 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "routing_discharge_port_name",
                table: "routing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "routing_load_port_name",
                table: "routing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_destination_name",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_discharge_port_name",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_load_port_name",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_origin_name",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "routing_discharge_port_name",
                table: "routing");

            migrationBuilder.DropColumn(
                name: "routing_load_port_name",
                table: "routing");

            migrationBuilder.DropColumn(
                name: "con_destination_name",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_discharge_port_name",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_load_port_name",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_origin_name",
                table: "con_consol");
        }
    }
}
