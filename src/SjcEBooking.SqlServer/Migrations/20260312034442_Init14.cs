using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init14 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sys_group",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true, defaultValue: "Y"),
                    desc = table.Column<string>(type: "ntext", nullable: true),
                    is_admin = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true, defaultValue: "N"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_group_pk", x => x.Id);
                },
                comment: "group");

            migrationBuilder.CreateTable(
                name: "sys_group_permission",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    group_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    company_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    branch_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    dept_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    is_allow = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_group_permission_pk", x => x.Id);
                },
                comment: "group permission");

            migrationBuilder.CreateTable(
                name: "sys_group_permission_name",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    group_permission_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    permission_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_group_permission_name_pk", x => x.Id);
                },
                comment: "group permission name");

            migrationBuilder.CreateTable(
                name: "sys_group_user",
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
                    table.PrimaryKey("sys_group_user_pk", x => x.Id);
                },
                comment: "group user");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sys_group");

            migrationBuilder.DropTable(
                name: "sys_group_permission");

            migrationBuilder.DropTable(
                name: "sys_group_permission_name");

            migrationBuilder.DropTable(
                name: "sys_group_user");
        }
    }
}
