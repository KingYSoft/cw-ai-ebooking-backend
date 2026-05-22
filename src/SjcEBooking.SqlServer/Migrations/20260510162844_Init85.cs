using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init85 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "addr_language",
                table: "org_address",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "baiwang_invoice",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    serial_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    order_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    biz_order_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    invoice_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    digit_invoice_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    status_message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    invoice_time = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    invoice_total_price_tax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    buyer_name = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    seller_name = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    tax_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pdf_url = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    deliver_short_url = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("baiwang_invoice_pk", x => x.Id);
                },
                comment: "baiwang invoice");

            migrationBuilder.CreateTable(
                name: "con_cost",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    sequence = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    cost_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    invoice_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    invoice_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ts_cost_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ts_gst_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    vat_class = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    exchange_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    home_cost_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    billing_party_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    apportion_method = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    payment_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    payment_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bank_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_ar_invoice = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tth_ap_invoice = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sys_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    parent_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "ntext", nullable: true),
                    tax_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consol_cost_owner = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    rating_behavior = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("con_cost_pk", x => x.Id);
                },
                comment: "consol cost");

            migrationBuilder.CreateTable(
                name: "org_ar_terms",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    invoice_class = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_invoice_term = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_invoice_days = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    payment_method = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_detail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    direction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sys_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sys_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    job_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transport_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("org_ar_terms_pk", x => x.Id);
                },
                comment: "org ar terms");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_is_cancelled",
                table: "baiwang_invoice",
                column: "is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_pk",
                table: "baiwang_invoice",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_con_cost_is_cancelled",
                table: "con_cost",
                column: "is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_con_cost_pk",
                table: "con_cost",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_org_ar_terms_is_active",
                table: "org_ar_terms",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_org_ar_terms_pk",
                table: "org_ar_terms",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "baiwang_invoice");

            migrationBuilder.DropTable(
                name: "con_cost");

            migrationBuilder.DropTable(
                name: "org_ar_terms");

            migrationBuilder.DropColumn(
                name: "addr_language",
                table: "org_address");
        }
    }
}
