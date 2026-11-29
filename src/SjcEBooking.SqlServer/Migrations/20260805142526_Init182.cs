using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init182 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "baiwang_digital_account",
                table: "sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "百望数电账号，用于电子开发票");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "baiwang_digital_account",
                table: "sys_user");
        }
    }
}
