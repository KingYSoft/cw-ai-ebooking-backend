using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init71 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "pac_container_count",
                table: "pac_job_packing",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "pac_container_num",
                table: "pac_job_packing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "pac_container_type",
                table: "pac_job_packing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "pac_seal_num",
                table: "pac_job_packing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "pac_container_count",
                table: "pac_job_packing");

            migrationBuilder.DropColumn(
                name: "pac_container_num",
                table: "pac_job_packing");

            migrationBuilder.DropColumn(
                name: "pac_container_type",
                table: "pac_job_packing");

            migrationBuilder.DropColumn(
                name: "pac_seal_num",
                table: "pac_job_packing");
        }
    }
}
