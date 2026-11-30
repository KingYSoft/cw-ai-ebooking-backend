using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init67 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ttl_home_invoice_amount",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_invoice_currency",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_invoice_exchange",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_home_invoice_amount",
                table: "ttl_temp_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_invoice_currency",
                table: "ttl_temp_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_invoice_exchange",
                table: "ttl_temp_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tth_home_invoice_amount",
                table: "tth_transaction_header",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tth_invoice_currency",
                table: "tth_transaction_header",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tth_invoice_exchange",
                table: "tth_transaction_header",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_po_number",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_so_number",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "jch_sell_invoice_currency",
                table: "jch_job_charge",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "jch_sell_home_invoice_amount",
                table: "jch_job_charge",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "jch_sell_invoice_exchange",
                table: "jch_job_charge",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ctr_harmonised_code",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_po_number",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_so_number",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ttl_home_invoice_amount",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_invoice_currency",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_invoice_exchange",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_home_invoice_amount",
                table: "ttl_temp_lines");

            migrationBuilder.DropColumn(
                name: "ttl_invoice_currency",
                table: "ttl_temp_lines");

            migrationBuilder.DropColumn(
                name: "ttl_invoice_exchange",
                table: "ttl_temp_lines");

            migrationBuilder.DropColumn(
                name: "tth_home_invoice_amount",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_invoice_currency",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_invoice_exchange",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "shp_po_number",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_so_number",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "jch_sell_home_invoice_amount",
                table: "jch_job_charge");

            migrationBuilder.DropColumn(
                name: "jch_sell_invoice_exchange",
                table: "jch_job_charge");

            migrationBuilder.DropColumn(
                name: "ctr_harmonised_code",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "bkg_po_number",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_so_number",
                table: "bkg_booking");

            migrationBuilder.AlterColumn<string>(
                name: "jch_sell_invoice_currency",
                table: "jch_job_charge",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);
        }
    }
}
