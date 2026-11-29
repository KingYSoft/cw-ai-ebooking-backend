using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init198 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "warehouse_pk",
                table: "whs_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "warehouse order pk",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "remarks",
                table: "whs_e_docs",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "ntext",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "is_ebooking_visible",
                table: "whs_e_docs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "1 = ebooking visible",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ttl_pk",
                table: "whs_e_docs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "is_ebooking_visible",
                table: "job_e_docs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "1 = ebooking visible");

            migrationBuilder.AddColumn<int>(
                name: "is_forward",
                table: "job_e_docs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ttl_pk",
                table: "job_e_docs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "warehouse_pk",
                table: "job_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "warehouse order pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ttl_pk",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "is_ebooking_visible",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "is_forward",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "ttl_pk",
                table: "job_e_docs");

            migrationBuilder.DropColumn(
                name: "warehouse_pk",
                table: "job_e_docs");

            migrationBuilder.AlterColumn<string>(
                name: "warehouse_pk",
                table: "whs_e_docs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "warehouse order pk");

            migrationBuilder.AlterColumn<string>(
                name: "remarks",
                table: "whs_e_docs",
                type: "ntext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "is_ebooking_visible",
                table: "whs_e_docs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0,
                oldComment: "1 = ebooking visible");
        }
    }
}
