using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init145 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "inventory_pk",
                table: "whs_outbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "load_plan_item_pk",
                table: "whs_outbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_order_item_pk",
                table: "whs_outbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_order_pk",
                table: "whs_outbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "inventory_pk",
                table: "whs_load_plan_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_order_item_pk",
                table: "whs_load_plan_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_order_pk",
                table: "whs_load_plan_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "after_weight",
                table: "whs_inventory_transaction",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "after_cbm",
                table: "whs_inventory_transaction",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "load_plan_item_pk",
                table: "whs_inventory_transaction",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "load_plan_pk",
                table: "whs_inventory_transaction",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "whs_inventory_transaction",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "whs_inventory",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_order_item_pk",
                table: "whs_inventory",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_order_pk",
                table: "whs_inventory",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_order_item_pk",
                table: "whs_inbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_order_pk",
                table: "whs_inbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "inventory_pk",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "load_plan_item_pk",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "whs_order_item_pk",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "whs_order_pk",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "inventory_pk",
                table: "whs_load_plan_item");

            migrationBuilder.DropColumn(
                name: "whs_order_item_pk",
                table: "whs_load_plan_item");

            migrationBuilder.DropColumn(
                name: "whs_order_pk",
                table: "whs_load_plan_item");

            migrationBuilder.DropColumn(
                name: "load_plan_item_pk",
                table: "whs_inventory_transaction");

            migrationBuilder.DropColumn(
                name: "load_plan_pk",
                table: "whs_inventory_transaction");

            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "whs_inventory_transaction");

            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "whs_inventory");

            migrationBuilder.DropColumn(
                name: "whs_order_item_pk",
                table: "whs_inventory");

            migrationBuilder.DropColumn(
                name: "whs_order_pk",
                table: "whs_inventory");

            migrationBuilder.DropColumn(
                name: "whs_order_item_pk",
                table: "whs_inbound_item");

            migrationBuilder.DropColumn(
                name: "whs_order_pk",
                table: "whs_inbound_item");

            migrationBuilder.AlterColumn<string>(
                name: "after_weight",
                table: "whs_inventory_transaction",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,5)",
                oldPrecision: 18,
                oldScale: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "after_cbm",
                table: "whs_inventory_transaction",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,5)",
                oldPrecision: 18,
                oldScale: 5,
                oldNullable: true);
        }
    }
}
