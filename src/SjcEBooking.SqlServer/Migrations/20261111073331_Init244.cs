using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init244 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ttl_temp_lines_profit_report",
                table: "ttl_temp_lines",
                columns: new[] { "ttl_job", "ttl_is_cancelled", "ttl_line_type", "ttl_tth" })
                .Annotation("SqlServer:Include", new[] { "job_charge_pk", "ttl_home_amount" });

            migrationBuilder.CreateIndex(
                name: "IX_tth_transaction_header_profit_report",
                table: "tth_transaction_header",
                columns: new[] { "tth_job", "tth_is_cancelled", "tth_type", "tth_ledger", "tth_periodic_type" })
                .Annotation("SqlServer:Include", new[] { "tth_home_total" });

            migrationBuilder.CreateIndex(
                name: "IX_job_job_shp_first_job",
                table: "job_job",
                columns: new[] { "job_parent_table_code", "job_parent_id", "job_is_active", "CreationTime", "pk" })
                .Annotation("SqlServer:Include", new[] { "job_status", "job_company", "job_department", "job_direction", "job_open_date" });

            migrationBuilder.CreateIndex(
                name: "IX_jch_job_charge_profit_report",
                table: "jch_job_charge",
                columns: new[] { "jch_job", "jch_is_locked", "jch_line_type" })
                .Annotation("SqlServer:Include", new[] { "jch_home_sell_amt", "jch_ts_sell_amt", "jch_home_cost_amt", "jch_ts_cost_amt" });

            migrationBuilder.CreateIndex(
                name: "IX_jch_con_charge_profit_report",
                table: "jch_con_charge",
                columns: new[] { "jch_job", "jch_line_type" })
                .Annotation("SqlServer:Include", new[] { "pk" });

            migrationBuilder.CreateIndex(
                name: "IX_con_cost_profit_report",
                table: "con_cost",
                columns: new[] { "consol_cost_owner", "is_cancelled", "sys_branch", "sys_department", "job_pk" });

            migrationBuilder.CreateIndex(
                name: "IX_add_job_address_report_first",
                table: "add_job_address",
                columns: new[] { "add_parent_table_code", "add_parent_id", "add_address_type", "add_is_active", "Id" })
                .Annotation("SqlServer:Include", new[] { "add_address_code", "add_address_name" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ttl_temp_lines_profit_report",
                table: "ttl_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_tth_transaction_header_profit_report",
                table: "tth_transaction_header");

            migrationBuilder.DropIndex(
                name: "IX_job_job_shp_first_job",
                table: "job_job");

            migrationBuilder.DropIndex(
                name: "IX_jch_job_charge_profit_report",
                table: "jch_job_charge");

            migrationBuilder.DropIndex(
                name: "IX_jch_con_charge_profit_report",
                table: "jch_con_charge");

            migrationBuilder.DropIndex(
                name: "IX_con_cost_profit_report",
                table: "con_cost");

            migrationBuilder.DropIndex(
                name: "IX_add_job_address_report_first",
                table: "add_job_address");
        }
    }
}
