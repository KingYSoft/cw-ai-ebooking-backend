using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init154 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "woi_hs_code",
                table: "whs_order_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "hs code");

            migrationBuilder.AlterColumn<string>(
                name: "port_of_discharge",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "port of discharge code",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "destination",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "destination code",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "consignee_code",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "consignee code");

            migrationBuilder.AddColumn<string>(
                name: "consignee_pk",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "consignee pk");

            migrationBuilder.AddColumn<string>(
                name: "destination_name",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "destination name");

            migrationBuilder.AddColumn<string>(
                name: "market_type",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "market type");

            migrationBuilder.AddColumn<string>(
                name: "notify_party_code",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "notify party code");

            migrationBuilder.AddColumn<string>(
                name: "notify_party_pk",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "notify party pk");

            migrationBuilder.AddColumn<string>(
                name: "port_of_discharge_name",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "port of discharge name");

            migrationBuilder.AddColumn<string>(
                name: "so_market",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "so market");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "woi_hs_code",
                table: "whs_order_item");

            migrationBuilder.DropColumn(
                name: "consignee_code",
                table: "whs_market");

            migrationBuilder.DropColumn(
                name: "consignee_pk",
                table: "whs_market");

            migrationBuilder.DropColumn(
                name: "destination_name",
                table: "whs_market");

            migrationBuilder.DropColumn(
                name: "market_type",
                table: "whs_market");

            migrationBuilder.DropColumn(
                name: "notify_party_code",
                table: "whs_market");

            migrationBuilder.DropColumn(
                name: "notify_party_pk",
                table: "whs_market");

            migrationBuilder.DropColumn(
                name: "port_of_discharge_name",
                table: "whs_market");

            migrationBuilder.DropColumn(
                name: "so_market",
                table: "whs_market");

            migrationBuilder.AlterColumn<string>(
                name: "port_of_discharge",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "port of discharge code");

            migrationBuilder.AlterColumn<string>(
                name: "destination",
                table: "whs_market",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "destination code");
        }
    }
}
