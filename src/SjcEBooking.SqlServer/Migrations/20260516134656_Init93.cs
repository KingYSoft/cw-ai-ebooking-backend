using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init93 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "con_temp_lines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    job_charge_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    ttl_is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ttl_line_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_sequence = table.Column<int>(type: "int", nullable: true),
                    ttl_desc = table.Column<string>(type: "ntext", nullable: true),
                    ttl_gstvat = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_gstvat_basis = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_gstvat_tax_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_withholding_tax = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_unit_qty = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_unit_price = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_ts_unit_price = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_ts_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_ts_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_home_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_home_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_exchange_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_post_period = table.Column<int>(type: "int", nullable: true),
                    ttl_post_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_reverse_period = table.Column<int>(type: "int", nullable: true),
                    ttl_reverse_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_is_final_charge = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ttl_rev_recognition_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_tth = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_job = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_billing_party = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_govt_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_gstvat_extra = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_tax_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_gb_tax_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_temp_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "临时账单号"),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_home_invoice_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_invoice_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_invoice_exchange = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    ttl_consolidated_invoice_ref = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("con_temp_lines_pk", x => x.Id);
                },
                comment: "con temp lines");

            migrationBuilder.CreateTable(
                name: "jch_con_charge",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    jch_job = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_jh_internal_job = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ge_internal_dept = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_gb_internal_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_charge_desc = table.Column<string>(type: "ntext", nullable: true),
                    jch_cost_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_rated = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_cost_rating_override = table.Column<int>(type: "int", nullable: true),
                    jch_ts_cost_amt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_agent_declared_cost_amt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_home_cost_amt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_cost_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ts_cost_ex_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_at_cost_gst_rate = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_at_cost_gst_rate_value = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_ts_cost_gst_amt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_a9_cost_vat_class = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_aw_cost_wht_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_ts_cost_wht_amt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_estimated_cost = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_ap_line_posting_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ap_invoice_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ap_invoice_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ap_number_of_supporting_documents = table.Column<int>(type: "int", nullable: true),
                    jch_payment_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_payment_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cheque_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_al_ap_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_declared_os_cost_amt = table.Column<int>(type: "int", nullable: true),
                    jch_pro_forma_cost = table.Column<int>(type: "int", nullable: true),
                    jch_sell_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_invoice_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_invoice_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_ts_sell_ex_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_ts_sell_amt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_a9_sell_vat_class = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_agent_declared_sell_amt = table.Column<int>(type: "int", nullable: true),
                    jch_home_sell_amt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_sell_rated = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_sell_rating_override = table.Column<int>(type: "int", nullable: true),
                    jch_at_sell_gst_rate = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_at_sell_gst_rate_value = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_aw_sell_wht_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_ts_sell_wht_amt = table.Column<int>(type: "int", nullable: true),
                    jch_sell_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_al_ar_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_al_cfx_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_estimated_revenue = table.Column<int>(type: "int", nullable: true),
                    jch_is_included_in_profit_share = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_charge_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_margin_percentage = table.Column<int>(type: "int", nullable: true),
                    jch_ar_number_of_supporting_documents = table.Column<int>(type: "int", nullable: true),
                    jch_invoice_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_pro_forma_revenue = table.Column<int>(type: "int", nullable: true),
                    jch_prevent_invoice_print_grouping = table.Column<int>(type: "int", nullable: true),
                    jch_display_sequence = table.Column<int>(type: "int", nullable: true),
                    jch_ar_line_posting_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_order_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_op_product = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_product_quantity = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_e6 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_govt_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_e6_gateway_sell_header = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_jch_revenue_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_line_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_govt_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_tax_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_tax_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_is_cost_tax_amount_overridden = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_ap_document_received_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cost_supply_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_supply_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cal_ap_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_cal_ar_line = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_gb_cost_tax_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_gb_sell_tax_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_is_ap_cash_advance = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_is_ar_cash_advance = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_is_spot_cost = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    jch_is_locked = table.Column<int>(type: "int", nullable: false),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sort_num = table.Column<int>(type: "int", nullable: false),
                    jch_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_home_invoice_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_sell_invoice_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    jch_sell_invoice_exchange = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_ts_sell_gst_amt = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    jch_apportion_method = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("jch_con_charge_pk", x => x.Id);
                },
                comment: "con charge");

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_pk",
                table: "con_temp_lines",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_jch_con_charge_pk",
                table: "jch_con_charge",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "con_temp_lines");

            migrationBuilder.DropTable(
                name: "jch_con_charge");
        }
    }
}
