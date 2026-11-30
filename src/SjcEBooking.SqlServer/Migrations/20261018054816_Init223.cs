using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init223 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "from_docs_edi",
                table: "gen_edi_json",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_gen_edi_json_from_docs_edi",
                table: "gen_edi_json",
                column: "from_docs_edi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_gen_edi_json_from_docs_edi",
                table: "gen_edi_json");

            migrationBuilder.DropColumn(
                name: "from_docs_edi",
                table: "gen_edi_json");
        }
    }
}
