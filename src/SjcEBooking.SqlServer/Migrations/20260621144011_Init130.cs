using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init130 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ebooking_sys_group",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    desc = table.Column<string>(type: "ntext", nullable: true),
                    is_admin = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true, defaultValue: "N"),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_sys_group_pk", x => x.Id);
                },
                comment: "ebooking group");

            migrationBuilder.CreateTable(
                name: "ebooking_sys_group_permission_name",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    group_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    permission_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_sys_group_permission_name_pk", x => x.Id);
                },
                comment: "group permission");

            migrationBuilder.CreateTable(
                name: "ebooking_sys_group_user",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    user_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    group_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_sys_group_user_pk", x => x.Id);
                },
                comment: "ebooking group user");

            migrationBuilder.CreateTable(
                name: "ebooking_sys_user",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    can_login = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    is_admin = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    short_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ui_language = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    login_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    password_hash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    full_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    gender = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    work_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    work_extension = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mobile_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_password_change_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    password_never_expire = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    next_review_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_logon_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_robot = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_two_factor_authentication_enabled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_sys_user_pk", x => x.Id);
                },
                comment: "EBooking User");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_group_pk",
                table: "ebooking_sys_group",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_group_permission_name_group_pk",
                table: "ebooking_sys_group_permission_name",
                column: "group_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_group_permission_name_permission_name",
                table: "ebooking_sys_group_permission_name",
                column: "permission_name");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_group_permission_name_pk",
                table: "ebooking_sys_group_permission_name",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_group_user_pk",
                table: "ebooking_sys_group_user",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_group_user_group_user",
                table: "ebooking_sys_group_user",
                columns: new[] { "group_pk", "user_pk" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_pk",
                table: "ebooking_sys_user",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_pk_active_login",
                table: "ebooking_sys_user",
                columns: new[] { "pk", "is_active", "can_login" })
                .Annotation("SqlServer:Include", new[] { "email_address", "full_name" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_sys_group");

            migrationBuilder.DropTable(
                name: "ebooking_sys_group_permission_name");

            migrationBuilder.DropTable(
                name: "ebooking_sys_group_user");

            migrationBuilder.DropTable(
                name: "ebooking_sys_user");
        }
    }
}
