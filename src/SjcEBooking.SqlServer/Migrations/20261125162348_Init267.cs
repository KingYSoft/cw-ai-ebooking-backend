using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init267 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_add_job_address_add_is_active_add_parent_id_add_parent_table_code_add_address_type_add_address_code",
                table: "add_job_address",
                columns: new[] { "add_is_active", "add_parent_id", "add_parent_table_code", "add_address_type", "add_address_code" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_add_job_address_add_is_active_add_parent_id_add_parent_table_code_add_address_type_add_address_code",
                table: "add_job_address");
        }
    }
}
