using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init219 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ttl_pk",
                table: "whs_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "gen_edi_time",
                table: "whs_e_docs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "is_gen_edi",
                table: "whs_e_docs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "ttl_pk",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "gen_edi_time",
                table: "job_e_docs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "is_gen_edi",
                table: "job_e_docs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gen_edi_time",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "is_gen_edi",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "gen_edi_time",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "is_gen_edi",
                table: "job_e_docs");

            migrationBuilder.AlterColumn<string>(
                name: "ttl_pk",
                table: "whs_e_docs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ttl_pk",
                table: "job_e_docs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);
        }
    }
}
