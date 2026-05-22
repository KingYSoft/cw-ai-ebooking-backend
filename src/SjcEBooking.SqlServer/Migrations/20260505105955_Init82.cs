using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init82 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_cost_center",
                table: "sys_dept");

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "sys_dept",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sys_branch",
                table: "sys_dept",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sys_company",
                table: "sys_dept",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "name",
                table: "sys_dept");

            migrationBuilder.DropColumn(
                name: "sys_branch",
                table: "sys_dept");

            migrationBuilder.DropColumn(
                name: "sys_company",
                table: "sys_dept");

            migrationBuilder.AddColumn<int>(
                name: "is_cost_center",
                table: "sys_dept",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
