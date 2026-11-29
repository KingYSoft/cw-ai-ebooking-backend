using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init235 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "is_published",
                table: "whs_e_docs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "published_by",
                table: "whs_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "published_time",
                table: "whs_e_docs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "is_published",
                table: "job_e_docs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "published_by",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "published_time",
                table: "job_e_docs",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_published",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "published_by",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "published_time",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "is_published",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "published_by",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "published_time",
                table: "job_e_docs");
        }
    }
}
