using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init107 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cost_pk",
                table: "con_temp_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_cost_pk",
                table: "con_temp_lines",
                column: "cost_pk");

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_job_charge_pk",
                table: "con_temp_lines",
                column: "job_charge_pk");

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_ttl_branch",
                table: "con_temp_lines",
                column: "ttl_branch");

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_ttl_company",
                table: "con_temp_lines",
                column: "ttl_company");

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_ttl_is_cancelled",
                table: "con_temp_lines",
                column: "ttl_is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_ttl_is_final_charge",
                table: "con_temp_lines",
                column: "ttl_is_final_charge");

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_ttl_job",
                table: "con_temp_lines",
                column: "ttl_job");

            migrationBuilder.CreateIndex(
                name: "IX_con_temp_lines_ttl_tth",
                table: "con_temp_lines",
                column: "ttl_tth");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_cost_pk",
                table: "con_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_job_charge_pk",
                table: "con_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_ttl_branch",
                table: "con_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_ttl_company",
                table: "con_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_ttl_is_cancelled",
                table: "con_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_ttl_is_final_charge",
                table: "con_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_ttl_job",
                table: "con_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_con_temp_lines_ttl_tth",
                table: "con_temp_lines");

            migrationBuilder.DropColumn(
                name: "cost_pk",
                table: "con_temp_lines");
        }
    }
}
