using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init129 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "approve_user_id",
                table: "job_approve",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "request_user_id",
                table: "job_approve",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "approve_user_id",
                table: "job_approve");

            migrationBuilder.DropColumn(
                name: "request_user_id",
                table: "job_approve");
        }
    }
}
