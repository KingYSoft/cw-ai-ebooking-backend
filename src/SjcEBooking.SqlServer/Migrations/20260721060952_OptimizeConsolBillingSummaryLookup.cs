using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class OptimizeConsolBillingSummaryLookup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_billing_summary_lookup",
                table: "con_temp_lines",
                columns: new[] { "cost_pk", "job_charge_pk", "ttl_is_cancelled" })
                .Annotation("SqlServer:Include", new[] { "ttl_tth" });

            migrationBuilder.CreateIndex(
                name: "IX_con_cost_billing_summary_lookup",
                table: "con_cost",
                columns: new[] { "job_pk", "sys_branch", "is_cancelled", "consol_cost_owner" })
                .Annotation("SqlServer:Include", new[] { "home_sell_amount", "home_cost_amount" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_billing_summary_lookup",
                table: "con_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_con_cost_billing_summary_lookup",
                table: "con_cost");
        }
    }
}
