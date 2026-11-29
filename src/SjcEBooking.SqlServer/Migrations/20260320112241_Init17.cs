using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sys_company_announcement",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    an_title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    an_content = table.Column<string>(type: "ntext", nullable: true),
                    an_type = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    an_priority = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    an_status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    an_target_audience = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, defaultValue: "0"),
                    an_target_user_ids = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    an_publish_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    an_expire_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    an_view_count = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    an_is_top = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    an_attachment_urls = table.Column<string>(type: "ntext", nullable: true),
                    an_summary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    an_cover_image = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_company_announcement_pk", x => x.Id);
                },
                comment: "company announcement");

            migrationBuilder.CreateIndex(
                name: "IX_sys_company_announcement_an_expire_time",
                table: "sys_company_announcement",
                column: "an_expire_time");

            migrationBuilder.CreateIndex(
                name: "IX_sys_company_announcement_an_is_top_an_publish_time",
                table: "sys_company_announcement",
                columns: new[] { "an_is_top", "an_publish_time" });

            migrationBuilder.CreateIndex(
                name: "IX_sys_company_announcement_an_status_an_publish_time",
                table: "sys_company_announcement",
                columns: new[] { "an_status", "an_publish_time" });

            migrationBuilder.CreateIndex(
                name: "IX_sys_company_announcement_an_status_an_type_an_publish_time",
                table: "sys_company_announcement",
                columns: new[] { "an_status", "an_type", "an_publish_time" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sys_company_announcement");
        }
    }
}
