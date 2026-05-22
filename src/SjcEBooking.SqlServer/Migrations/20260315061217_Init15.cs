using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "shop_name",
                table: "tak_ship_business",
                newName: "voyage");

            migrationBuilder.RenameColumn(
                name: "ship_manager",
                table: "tak_ship_business",
                newName: "vessel_owner");

            migrationBuilder.RenameColumn(
                name: "ship_builder",
                table: "tak_ship_business",
                newName: "vessel_name");

            migrationBuilder.AddColumn<string>(
                name: "consol_number",
                table: "tak_ship_business",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "mbl_number",
                table: "tak_ship_business",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vessel_builder",
                table: "tak_ship_business",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "consol_number",
                table: "tak_ship_business");

            migrationBuilder.DropColumn(
                name: "mbl_number",
                table: "tak_ship_business");

            migrationBuilder.DropColumn(
                name: "vessel_builder",
                table: "tak_ship_business");

            migrationBuilder.RenameColumn(
                name: "voyage",
                table: "tak_ship_business",
                newName: "shop_name");

            migrationBuilder.RenameColumn(
                name: "vessel_owner",
                table: "tak_ship_business",
                newName: "ship_manager");

            migrationBuilder.RenameColumn(
                name: "vessel_name",
                table: "tak_ship_business",
                newName: "ship_builder");
        }
    }
}
