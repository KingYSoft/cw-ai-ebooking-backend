using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init171 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ttl_remarks",
                table: "ttl_temp_lines",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_remarks",
                table: "tth_transaction_header",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "is_auto",
                table: "gen_edi_json",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "con_ata",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_atd",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_gen_edi_json_is_auto",
                table: "gen_edi_json",
                column: "is_auto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_gen_edi_json_is_auto",
                table: "gen_edi_json");

            migrationBuilder.DropColumn(
                name: "ttl_remarks",
                table: "ttl_temp_lines");

            migrationBuilder.DropColumn(
                name: "tth_remarks",
                table: "tth_transaction_header");

            migrationBuilder.DropColumn(
                name: "is_auto",
                table: "gen_edi_json");

            migrationBuilder.DropColumn(
                name: "con_ata",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_atd",
                table: "con_consol");
        }
    }
}
