using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init137 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "org_is_broker_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_broker_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_consignee_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_consignee_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_consignor_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_consignor_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_forwarder_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_forwarder_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_payable_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_payable_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_receivable_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_receivable_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_shipping_line_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_shipping_line_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_temp_account_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_temp_account_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_transport_client_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_transport_client_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_warehouse_client_trucking",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "org_is_warehouse_client_warehouse",
                table: "org_header",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "org_is_broker_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_broker_warehouse",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_consignee_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_consignee_warehouse",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_consignor_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_consignor_warehouse",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_forwarder_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_forwarder_warehouse",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_payable_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_payable_warehouse",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_receivable_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_receivable_warehouse",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_shipping_line_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_shipping_line_warehouse",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_temp_account_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_temp_account_warehouse",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_transport_client_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_transport_client_warehouse",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_warehouse_client_trucking",
                table: "org_header");

            migrationBuilder.DropColumn(
                name: "org_is_warehouse_client_warehouse",
                table: "org_header");
        }
    }
}
