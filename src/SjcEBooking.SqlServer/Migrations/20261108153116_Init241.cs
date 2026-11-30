using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init241 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "whs_delivery_reminder_config",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    config_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    config_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    reminder_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    time_zone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    send_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    send_days = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    recipient_emails = table.Column<string>(type: "ntext", nullable: true),
                    cc_emails = table.Column<string>(type: "ntext", nullable: true),
                    bcc_emails = table.Column<string>(type: "ntext", nullable: true),
                    email_subject = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    max_retry_count = table.Column<int>(type: "int", nullable: false),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_delivery_reminder_config_pk", x => x.Id);
                },
                comment: "whs delivery reminder config");

            migrationBuilder.CreateTable(
                name: "whs_delivery_reminder_log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    config_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    reminder_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    report_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    scheduled_send_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    actual_send_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    recipient_emails = table.Column<string>(type: "ntext", nullable: true),
                    cc_emails = table.Column<string>(type: "ntext", nullable: true),
                    bcc_emails = table.Column<string>(type: "ntext", nullable: true),
                    email_subject = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    trigger_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    retry_count = table.Column<int>(type: "int", nullable: false),
                    parent_log_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    error_message = table.Column<string>(type: "ntext", nullable: true),
                    skip_reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    attachment_name = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_delivery_reminder_log_pk", x => x.Id);
                },
                comment: "whs holiday");

            migrationBuilder.CreateTable(
                name: "whs_holiday",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    holiday_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    holiday_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    holiday_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_holiday_pk", x => x.Id);
                },
                comment: "whs holiday");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_reminder_config_is_active",
                table: "whs_delivery_reminder_config",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_reminder_config_is_active_config_code",
                table: "whs_delivery_reminder_config",
                columns: new[] { "is_active", "config_code" });

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_reminder_config_pk",
                table: "whs_delivery_reminder_config",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_reminder_log_pk",
                table: "whs_delivery_reminder_log",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_holiday_is_active",
                table: "whs_holiday",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_whs_holiday_is_active_country_code_holiday_date_warehouse_pk",
                table: "whs_holiday",
                columns: new[] { "is_active", "country_code", "holiday_date", "warehouse_pk" });

            migrationBuilder.CreateIndex(
                name: "IX_whs_holiday_pk",
                table: "whs_holiday",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_delivery_reminder_config");

            migrationBuilder.DropTable(
                name: "whs_delivery_reminder_log");

            migrationBuilder.DropTable(
                name: "whs_holiday");
        }
    }
}
