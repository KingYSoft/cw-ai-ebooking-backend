using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeDashboardIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ttl_temp_lines_home_draft_bill",
                table: "ttl_temp_lines",
                columns: new[] { "ttl_branch", "ttl_is_cancelled", "ttl_post_date", "ttl_job" });

            migrationBuilder.CreateIndex(
                name: "IX_job_job_home_branch_parent",
                table: "job_job",
                columns: new[] { "job_branch", "job_parent_table_code", "job_is_active", "job_parent_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ttl_temp_lines_home_draft_bill",
                table: "ttl_temp_lines");

            migrationBuilder.DropIndex(
                name: "IX_job_job_home_branch_parent",
                table: "job_job");
        }
    }
}
