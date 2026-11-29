using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init229 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sys_email",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    company_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    branch_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dept_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_code_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_code_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    subject = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    body_html = table.Column<string>(type: "ntext", nullable: true),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, defaultValue: "DRAFT"),
                    scheduled_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    sent_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    failed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    failure_reason = table.Column<string>(type: "ntext", nullable: true),
                    last_attempt_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_email_pk", x => x.Id);
                },
                comment: "system email");

            migrationBuilder.CreateTable(
                name: "sys_email_attachment",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    email_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    file_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    file_path = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    is_default_file = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_email_attachment_pk", x => x.Id);
                },
                comment: "system email attachment");

            migrationBuilder.CreateTable(
                name: "sys_email_recipient",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    email_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email_address = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    display_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    recipient_type = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_email_recipient_pk", x => x.Id);
                },
                comment: "system email recipient");

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_company_branch_dept_creation",
                table: "sys_email",
                columns: new[] { "company_pk", "branch_pk", "dept_pk", "CreationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_pk",
                table: "sys_email",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_status_scheduled_at_id",
                table: "sys_email",
                columns: new[] { "status", "scheduled_at", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_attachment_email_pk",
                table: "sys_email_attachment",
                column: "email_pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_attachment_pk",
                table: "sys_email_attachment",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_recipient_email_address",
                table: "sys_email_recipient",
                column: "email_address");

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_recipient_email_pk_recipient_type",
                table: "sys_email_recipient",
                columns: new[] { "email_pk", "recipient_type" });

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_recipient_pk",
                table: "sys_email_recipient",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sys_email");

            migrationBuilder.DropTable(
                name: "sys_email_attachment");

            migrationBuilder.DropTable(
                name: "sys_email_recipient");
        }
    }
}
