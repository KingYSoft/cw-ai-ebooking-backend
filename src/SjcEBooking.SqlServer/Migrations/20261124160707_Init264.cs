using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init264 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "processing_log",
                table: "gen_edi_json",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "processing_status_code",
                table: "gen_edi_json",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "processing_log",
                table: "gen_edi_json");

            migrationBuilder.DropColumn(
                name: "processing_status_code",
                table: "gen_edi_json");
        }
    }
}
