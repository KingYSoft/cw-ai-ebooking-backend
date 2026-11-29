using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init159 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "carrier_so_pk",
                table: "whs_order_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "b_l_number",
                table: "whs_carrier_so",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bol",
                table: "whs_carrier_so",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_cut_off",
                table: "whs_carrier_so",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "transport",
                table: "whs_carrier_so",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_plant_id",
                table: "whs_carrier_so",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "carrier_so_pk",
                table: "whs_order_container");

            migrationBuilder.DropColumn(
                name: "b_l_number",
                table: "whs_carrier_so");

            migrationBuilder.DropColumn(
                name: "bol",
                table: "whs_carrier_so");

            migrationBuilder.DropColumn(
                name: "doc_cut_off",
                table: "whs_carrier_so");

            migrationBuilder.DropColumn(
                name: "transport",
                table: "whs_carrier_so");

            migrationBuilder.DropColumn(
                name: "whs_plant_id",
                table: "whs_carrier_so");
        }
    }
}
