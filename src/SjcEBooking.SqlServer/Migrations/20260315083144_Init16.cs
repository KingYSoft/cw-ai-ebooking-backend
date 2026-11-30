using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init16 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ttl_a9_vat_class",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_ag",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_ag_percent_of",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_at",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_aw",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_input_gstvat_recoverable",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_jbb",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_percentage_of_period",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_place_of_supply",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_place_of_supply_type",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_post_to_gl",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_prevent_invoice_print_grouping",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_reverse_to_gl",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_supply_type",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_tax_extra_rate_denominator",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_tax_extra_rate_numerator",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_tax_rate_denominator",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "ttl_tax_rate_numerator",
                table: "ttl_transaction_lines");

            migrationBuilder.DropColumn(
                name: "tth_ag",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_agreed_payment_method",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_cash_basis_gst_indicator",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_cash_basis_gst_realised_to_gl",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_cheque_drawer",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_date_cleared_in_cashbook",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_drawer_bank",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_drawer_branch",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_government_allocated_id",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_is_os_outstanding_amount_applicable",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_not_allocated",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_number_of_supporting_documents",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_original_invoice_date",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_original_transaction_num",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_post_to_gl",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_posted_internal",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_posted_to_eft",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_receipt_batch_no",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_transaction_belongs_to_group",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "tth_xd_compliance_book",
                table: "tth_transaction_header");

            migrationBuilder.RenameColumn(
                name: "tth_os_tax_amount_other_taxes",
                table: "tth_transaction_header",
                newName: "tth_ts_tax_amount_other_taxes");

            migrationBuilder.RenameColumn(
                name: "tth_local_tax_amount_other_taxes",
                table: "tth_transaction_header",
                newName: "tth_home_tax_amount_other_taxes");

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_withholding_tax",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_unit_price",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_ts_unit_price",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_ts_amount",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_home_amount",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_gstvat_extra",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_gstvat_basis",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_gstvat",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_exchange_rate",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10);

            migrationBuilder.CreateTable(
                name: "ttl_temp_lines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    job_charge_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "related jch_job_charge pk"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    ttl_is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ttl_line_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_sequence = table.Column<int>(type: "int", nullable: true),
                    ttl_desc = table.Column<string>(type: "ntext", nullable: true),
                    ttl_gstvat = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ttl_gstvat_basis = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ttl_withholding_tax = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ttl_unit_qty = table.Column<int>(type: "int", nullable: true),
                    ttl_unit_price = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ttl_ts_unit_price = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ttl_ts_amount = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ttl_ts_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_home_amount = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ttl_home_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_exchange_rate = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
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
                    ttl_gstvat_extra = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    ttl_tax_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ttl_gb_tax_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ttl_temp_lines_pk", x => x.Id);
                },
                comment: "ttl temp lines");

            migrationBuilder.CreateIndex(
                name: "ttl_temp_lines_idx",
                table: "ttl_temp_lines",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ttl_temp_lines");

            migrationBuilder.RenameColumn(
                name: "tth_ts_tax_amount_other_taxes",
                table: "tth_transaction_header",
                newName: "tth_os_tax_amount_other_taxes");

            migrationBuilder.RenameColumn(
                name: "tth_home_tax_amount_other_taxes",
                table: "tth_transaction_header",
                newName: "tth_local_tax_amount_other_taxes");

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_withholding_tax",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_unit_price",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_ts_unit_price",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_ts_amount",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_home_amount",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_gstvat_extra",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_gstvat_basis",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_gstvat",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ttl_exchange_rate",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_a9_vat_class",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_ag",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_ag_percent_of",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ttl_at",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_aw",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_input_gstvat_recoverable",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ttl_jbb",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ttl_percentage_of_period",
                table: "ttl_transaction_lines",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_place_of_supply",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_place_of_supply_type",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_post_to_gl",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ttl_prevent_invoice_print_grouping",
                table: "ttl_transaction_lines",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_reverse_to_gl",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ttl_supply_type",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_tax_extra_rate_denominator",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_tax_extra_rate_numerator",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_tax_rate_denominator",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ttl_tax_rate_numerator",
                table: "ttl_transaction_lines",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "tth_ag",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_agreed_payment_method",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tth_cash_basis_gst_indicator",
                table: "tth_transaction_header",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tth_cash_basis_gst_realised_to_gl",
                table: "tth_transaction_header",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_cheque_drawer",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_date_cleared_in_cashbook",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_drawer_bank",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_drawer_branch",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_government_allocated_id",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tth_is_os_outstanding_amount_applicable",
                table: "tth_transaction_header",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "tth_not_allocated",
                table: "tth_transaction_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tth_number_of_supporting_documents",
                table: "tth_transaction_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_original_invoice_date",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_original_transaction_num",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_post_to_gl",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tth_posted_internal",
                table: "tth_transaction_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tth_posted_to_eft",
                table: "tth_transaction_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_receipt_batch_no",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_transaction_belongs_to_group",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_xd_compliance_book",
                table: "tth_transaction_header",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
