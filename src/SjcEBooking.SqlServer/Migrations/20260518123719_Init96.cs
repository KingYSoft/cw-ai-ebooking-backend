using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init96 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "red_deliver_short_url",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "red_digit_invoice_no",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "red_invoice_no",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "red_invoice_time",
                table: "baiwang_invoice",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "red_invoice_total_price_tax",
                table: "baiwang_invoice",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "red_order_no",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "red_pdf_url",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "red_serial_no",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "red_status",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "red_status_message",
                table: "baiwang_invoice",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "red_deliver_short_url",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_digit_invoice_no",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_invoice_no",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_invoice_time",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_invoice_total_price_tax",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_order_no",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_pdf_url",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_serial_no",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_status",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_status_message",
                table: "baiwang_invoice");
        }
    }
}
