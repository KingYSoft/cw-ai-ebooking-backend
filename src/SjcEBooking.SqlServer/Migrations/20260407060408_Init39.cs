using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init39 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "iso",
                table: "container_type",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "1 = ISO",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldDefaultValue: "N",
                oldComment: "Y = ISO");

            migrationBuilder.AlterColumn<int>(
                name: "is_active",
                table: "container_type",
                type: "int",
                nullable: false,
                defaultValue: 1,
                comment: "1 = active",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldDefaultValue: "Y",
                oldComment: "Y = active");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "iso",
                table: "container_type",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                defaultValue: "N",
                comment: "Y = ISO",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0,
                oldComment: "1 = ISO");

            migrationBuilder.AlterColumn<string>(
                name: "is_active",
                table: "container_type",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                defaultValue: "Y",
                comment: "Y = active",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1,
                oldComment: "1 = active");
        }
    }
}
