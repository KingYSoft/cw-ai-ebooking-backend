using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init222 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_t_background_job_info_exec_env",
                table: "t_background_job_info",
                column: "exec_env");

            migrationBuilder.CreateIndex(
                name: "IX_t_background_job_info_is_abandoned",
                table: "t_background_job_info",
                column: "is_abandoned");

            migrationBuilder.CreateIndex(
                name: "IX_t_background_job_info_next_try_time",
                table: "t_background_job_info",
                column: "next_try_time");

            migrationBuilder.CreateIndex(
                name: "IX_t_background_job_info_priority",
                table: "t_background_job_info",
                column: "priority");

            migrationBuilder.CreateIndex(
                name: "IX_t_background_job_info_try_count",
                table: "t_background_job_info",
                column: "try_count");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_t_background_job_info_exec_env",
                table: "t_background_job_info");

            migrationBuilder.DropIndex(
                name: "IX_t_background_job_info_is_abandoned",
                table: "t_background_job_info");

            migrationBuilder.DropIndex(
                name: "IX_t_background_job_info_next_try_time",
                table: "t_background_job_info");

            migrationBuilder.DropIndex(
                name: "IX_t_background_job_info_priority",
                table: "t_background_job_info");

            migrationBuilder.DropIndex(
                name: "IX_t_background_job_info_try_count",
                table: "t_background_job_info");
        }
    }
}
