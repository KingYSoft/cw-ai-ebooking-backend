using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init94 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "baiwang_invoice",
                type: "datetime2",
                nullable: true,
                comment: "Last Modification Time");

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "baiwang_invoice",
                type: "bigint",
                nullable: true,
                comment: "LastModifier User");

            migrationBuilder.AddColumn<string>(
                name: "branch_pk",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "buyer_tax_no",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_pk",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "error_code",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "error_message",
                table: "baiwang_invoice",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "is_red_invoice",
                table: "baiwang_invoice",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "origin_serial_no",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "red_time",
                table: "baiwang_invoice",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "remark",
                table: "baiwang_invoice",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "seller_tax_no",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "submit_time",
                table: "baiwang_invoice",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "success_time",
                table: "baiwang_invoice",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_pk",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vat_status",
                table: "baiwang_invoice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "baiwang_invoice_lines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    baiwang_invoice_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    source_ttl_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    merge_group = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    display_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_merged = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    line_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    goods_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    spec_model = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    qty = table.Column<int>(type: "int", nullable: true),
                    unit_price = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    tax_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    tax_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    amount_with_tax = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    billing_party = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    branch_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    company_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("baiwang_invoice_lines_pk", x => x.Id);
                },
                comment: "baiwang invoice lines");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_tth_pk",
                table: "baiwang_invoice",
                column: "tth_pk");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_lines_baiwang_invoice_pk",
                table: "baiwang_invoice_lines",
                column: "baiwang_invoice_pk");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_lines_is_cancelled",
                table: "baiwang_invoice_lines",
                column: "is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_lines_is_merged",
                table: "baiwang_invoice_lines",
                column: "is_merged");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_lines_pk",
                table: "baiwang_invoice_lines",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_lines_source_ttl_pk",
                table: "baiwang_invoice_lines",
                column: "source_ttl_pk");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_lines_tth_pk",
                table: "baiwang_invoice_lines",
                column: "tth_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "baiwang_invoice_lines");

            migrationBuilder.DropIndex(
                name: "IX_baiwang_invoice_tth_pk",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "branch_pk",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "buyer_tax_no",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "company_pk",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "error_code",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "error_message",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "is_red_invoice",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "origin_serial_no",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "red_time",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "remark",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "seller_tax_no",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "submit_time",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "success_time",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "tth_pk",
                table: "baiwang_invoice");

            migrationBuilder.DropColumn(
                name: "vat_status",
                table: "baiwang_invoice");
        }
    }
}
