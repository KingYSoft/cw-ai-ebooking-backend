using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init24 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "doc_cutoff_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "int_doc_cutoff_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "int_port_cutoff_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "int_vgm_cutoff_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "port_cutoff_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "so_confirm_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vgm_cutoff_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "doc_cutoff_date",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "int_doc_cutoff_date",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "int_port_cutoff_date",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "int_vgm_cutoff_date",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "port_cutoff_date",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "so_confirm_date",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "vgm_cutoff_date",
                table: "con_consol");
        }
    }
}
