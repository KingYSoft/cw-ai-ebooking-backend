using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "task_status");

            migrationBuilder.CreateTable(
                name: "conf_notice_trigger",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    has_enable = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    trigger_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    trigger_desc = table.Column<string>(type: "ntext", nullable: true),
                    trigger_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    trigger_value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    rule_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    rule_text = table.Column<string>(type: "ntext", nullable: true),
                    is_send_message = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true, defaultValue: "N"),
                    barnch_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    user_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    notice_subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    content = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    jump_url = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    notice_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("conf_notice_trigger_pk", x => x.Id);
                },
                comment: "notice trigger config");

            migrationBuilder.CreateTable(
                name: "dic_event_code",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    has_enable = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    event_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    event_desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    sort = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "sort")
                },
                constraints: table =>
                {
                    table.PrimaryKey("dic_event_code_pk", x => x.Id);
                },
                comment: "dic event code");

            migrationBuilder.CreateTable(
                name: "dic_notice_type_kind",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    has_enable = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sort = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "sort")
                },
                constraints: table =>
                {
                    table.PrimaryKey("dic_notice_type_kind_pk", x => x.Id);
                },
                comment: "dic notice type kind");

            migrationBuilder.CreateTable(
                name: "dsn_notice",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    user_id = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    notice_subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    content = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    status = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true, defaultValue: "N"),
                    jump_url = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    notice_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    first_read_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    sys_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sys_id = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    sys_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sys_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("dsn_notice_pk", x => x.Id);
                },
                comment: "dsn notice");

            migrationBuilder.CreateTable(
                name: "job_event_status",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    event_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    event_desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    event_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_event_status_pk", x => x.Id);
                },
                comment: "job event status");

            migrationBuilder.CreateTable(
                name: "job_event_task",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    sort = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "sort"),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    event_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    event_desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    event_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_event_task_pk", x => x.Id);
                },
                comment: "job event task");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "conf_notice_trigger");

            migrationBuilder.DropTable(
                name: "dic_event_code");

            migrationBuilder.DropTable(
                name: "dic_notice_type_kind");

            migrationBuilder.DropTable(
                name: "dsn_notice");

            migrationBuilder.DropTable(
                name: "job_event_status");

            migrationBuilder.DropTable(
                name: "job_event_task");

            migrationBuilder.CreateTable(
                name: "task_status",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    has_enable = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    sort = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "sort")
                },
                constraints: table =>
                {
                    table.PrimaryKey("task_status_pk", x => x.Id);
                },
                comment: "status");
        }
    }
}
