using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init181 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "charge_line_desc",
                table: "job_doc_data",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "default_template_code",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "charge_line_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "default_template_code",
                table: "job_doc_data");
        }
    }
}
