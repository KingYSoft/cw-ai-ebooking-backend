using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init57 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "vgm_cutoff_date",
                table: "con_consol",
                newName: "con_vgm_weight_unit");

            migrationBuilder.RenameColumn(
                name: "so_confirm_date",
                table: "con_consol",
                newName: "con_vgm_cut_off_date");

            migrationBuilder.RenameColumn(
                name: "port_cutoff_date",
                table: "con_consol",
                newName: "con_so_confirm_date");

            migrationBuilder.RenameColumn(
                name: "int_vgm_cutoff_date",
                table: "con_consol",
                newName: "con_port_cut_off_date");

            migrationBuilder.RenameColumn(
                name: "int_port_cutoff_date",
                table: "con_consol",
                newName: "con_port_cargo_cut_off_date");

            migrationBuilder.RenameColumn(
                name: "int_doc_cutoff_date",
                table: "con_consol",
                newName: "con_int_vgm_cut_off_date");

            migrationBuilder.RenameColumn(
                name: "doc_cutoff_date",
                table: "con_consol",
                newName: "con_int_port_cut_off_date");

            migrationBuilder.AddColumn<string>(
                name: "con_doc_cut_off_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_gate_in",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_int_doc_cut_off_date",
                table: "con_consol",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "con_vgm_weight",
                table: "con_consol",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "con_doc_cut_off_date",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_gate_in",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_int_doc_cut_off_date",
                table: "con_consol");

            migrationBuilder.DropColumn(
                name: "con_vgm_weight",
                table: "con_consol");

            migrationBuilder.RenameColumn(
                name: "con_vgm_weight_unit",
                table: "con_consol",
                newName: "vgm_cutoff_date");

            migrationBuilder.RenameColumn(
                name: "con_vgm_cut_off_date",
                table: "con_consol",
                newName: "so_confirm_date");

            migrationBuilder.RenameColumn(
                name: "con_so_confirm_date",
                table: "con_consol",
                newName: "port_cutoff_date");

            migrationBuilder.RenameColumn(
                name: "con_port_cut_off_date",
                table: "con_consol",
                newName: "int_vgm_cutoff_date");

            migrationBuilder.RenameColumn(
                name: "con_port_cargo_cut_off_date",
                table: "con_consol",
                newName: "int_port_cutoff_date");

            migrationBuilder.RenameColumn(
                name: "con_int_vgm_cut_off_date",
                table: "con_consol",
                newName: "int_doc_cutoff_date");

            migrationBuilder.RenameColumn(
                name: "con_int_port_cut_off_date",
                table: "con_consol",
                newName: "doc_cutoff_date");
        }
    }
}
