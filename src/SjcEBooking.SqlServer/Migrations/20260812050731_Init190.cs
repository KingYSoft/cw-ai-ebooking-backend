using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init190 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "after_package_quantity",
                table: "whs_inventory_transaction",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "before_package_quantity",
                table: "whs_inventory_transaction",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "change_package_quantity",
                table: "whs_inventory_transaction",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "baiwang_consolidated_invoice_ref",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "after_package_quantity",
                table: "whs_inventory_transaction");

            migrationBuilder.DropColumn(
                name: "before_package_quantity",
                table: "whs_inventory_transaction");

            migrationBuilder.DropColumn(
                name: "change_package_quantity",
                table: "whs_inventory_transaction");

            migrationBuilder.DropColumn(
                name: "baiwang_consolidated_invoice_ref",
                table: "baiwang_invoice");
        }
    }
}
