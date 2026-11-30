using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init128 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "is_allow",
                table: "sys_group_permission",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_pk_active_login",
                table: "sys_user",
                columns: new[] { "pk", "is_active", "can_login" })
                .Annotation("SqlServer:Include", new[] { "email_address", "full_name" });

            migrationBuilder.CreateIndex(
                name: "IX_sys_group_user_group_user",
                table: "sys_group_user",
                columns: new[] { "group_pk", "user_pk" });

            migrationBuilder.CreateIndex(
                name: "IX_sys_group_permission_name_permission",
                table: "sys_group_permission_name",
                columns: new[] { "group_permission_pk", "permission_name" });

            migrationBuilder.CreateIndex(
                name: "IX_sys_group_permission_dept_allow_group",
                table: "sys_group_permission",
                columns: new[] { "dept_pk", "is_allow", "group_pk" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_sys_user_pk_active_login",
                table: "sys_user");

            migrationBuilder.DropIndex(
                name: "IX_sys_group_user_group_user",
                table: "sys_group_user");

            migrationBuilder.DropIndex(
                name: "IX_sys_group_permission_name_permission",
                table: "sys_group_permission_name");

            migrationBuilder.DropIndex(
                name: "IX_sys_group_permission_dept_allow_group",
                table: "sys_group_permission");

            migrationBuilder.AlterColumn<string>(
                name: "is_allow",
                table: "sys_group_permission",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
