using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init38 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "is_active",
                table: "vessel_list",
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

            migrationBuilder.AlterColumn<int>(
                name: "is_active",
                table: "shipping_lines",
                type: "int",
                maxLength: 200,
                nullable: false,
                defaultValue: 1,
                comment: "1 = active",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldDefaultValue: "Y",
                oldComment: "Y = active");

            migrationBuilder.AlterColumn<int>(
                name: "is_active",
                table: "pdf_template",
                type: "int",
                nullable: false,
                defaultValue: 1,
                comment: "1 = active ",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldDefaultValue: "Y",
                oldComment: "Y = active ");

            migrationBuilder.AlterColumn<int>(
                name: "is_active",
                table: "commodity",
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

            migrationBuilder.AlterColumn<int>(
                name: "is_active",
                table: "bank",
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

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "audit_log",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "is_active",
                table: "airlines",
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
            migrationBuilder.DropColumn(
                name: "create_user",
                table: "audit_log");

            migrationBuilder.AlterColumn<string>(
                name: "is_active",
                table: "vessel_list",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                defaultValue: "Y",
                comment: "Y = active",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1,
                oldComment: "1 = active");

            migrationBuilder.AlterColumn<string>(
                name: "is_active",
                table: "shipping_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                defaultValue: "Y",
                comment: "Y = active",
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 200,
                oldDefaultValue: 1,
                oldComment: "1 = active");

            migrationBuilder.AlterColumn<string>(
                name: "is_active",
                table: "pdf_template",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                defaultValue: "Y",
                comment: "Y = active ",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1,
                oldComment: "1 = active ");

            migrationBuilder.AlterColumn<string>(
                name: "is_active",
                table: "commodity",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                defaultValue: "Y",
                comment: "Y = active",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1,
                oldComment: "1 = active");

            migrationBuilder.AlterColumn<string>(
                name: "is_active",
                table: "bank",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                defaultValue: "Y",
                comment: "Y = active",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1,
                oldComment: "1 = active");

            migrationBuilder.AlterColumn<string>(
                name: "is_active",
                table: "airlines",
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
