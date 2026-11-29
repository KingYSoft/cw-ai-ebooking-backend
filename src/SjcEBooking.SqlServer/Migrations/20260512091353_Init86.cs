using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init86 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ttl_vat_display_line_pk",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_vat_invoice_no",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_vat_item_name",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_vat_line_role",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_vat_merge_group",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_vat_source_pks",
                table: "ttl_transaction_lines",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_vat_spec_model",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_vat_tax_amount",
                table: "ttl_transaction_lines",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_vat_tax_rate",
                table: "ttl_transaction_lines",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_vat_unit",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tth_vat_has_merge",
                table: "tth_transaction_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "tth_vat_status",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ttl_vat_display_line_pk",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_vat_invoice_no",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_vat_item_name",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_vat_line_role",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_vat_merge_group",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_vat_source_pks",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_vat_spec_model",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_vat_tax_amount",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_vat_tax_rate",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_vat_unit",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "tth_vat_has_merge",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_vat_status",
                table: "tth_transaction_header");
        }
    }
}
