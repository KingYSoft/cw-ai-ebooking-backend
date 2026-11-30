using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init113 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "edi_number",
                table: "gen_edi_json",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ref_no",
                table: "gen_edi_json",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_gen_edi_json_edi_number",
                table: "gen_edi_json",
                column: "edi_number");

            migrationBuilder.CreateIndex(
                name: "IX_gen_edi_json_ref_no",
                table: "gen_edi_json",
                column: "ref_no");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_gen_edi_json_edi_number",
                table: "gen_edi_json");

            migrationBuilder.DropIndex(
                name: "IX_gen_edi_json_ref_no",
                table: "gen_edi_json");

            migrationBuilder.DropColumn(
                name: "edi_number",
                table: "gen_edi_json");

            migrationBuilder.DropColumn(
                name: "ref_no",
                table: "gen_edi_json");
        }
    }
}
