using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init265 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "doc_is_tigger_get_data",
                table: "job_doc_data",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "doc_is_tigger_get_data",
                table: "ebooking_job_doc_data",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "doc_is_tigger_get_data",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_is_tigger_get_data",
                table: "ebooking_job_doc_data");
        }
    }
}
