using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddJobStatusLookupIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ttl_transaction_lines_ttl_job",
                table: "ttl_transaction_lines",
                column: "ttl_job");

            migrationBuilder.CreateIndex(
                name: "IX_jch_job_charge_jch_job",
                table: "jch_job_charge",
                column: "jch_job");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ttl_transaction_lines_ttl_job",
                table: "ttl_transaction_lines");

            migrationBuilder.DropIndex(
                name: "IX_jch_job_charge_jch_job",
                table: "jch_job_charge");
        }
    }
}
