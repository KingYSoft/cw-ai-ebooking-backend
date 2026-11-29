using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init102 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "accural_account",
                table: "dic_charge_code",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "charge_group",
                table: "dic_charge_code",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "charge_other_group",
                table: "dic_charge_code",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cn_desc",
                table: "dic_charge_code",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cost_account",
                table: "dic_charge_code",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "revenue_account",
                table: "dic_charge_code",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vn_desc",
                table: "dic_charge_code",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wip_account",
                table: "dic_charge_code",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "accural_account",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "charge_group",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "charge_other_group",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "cn_desc",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "cost_account",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "revenue_account",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "vn_desc",
                table: "dic_charge_code");

            migrationBuilder.DropColumn(
                name: "wip_account",
                table: "dic_charge_code");
        }
    }
}
