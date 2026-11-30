using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init27 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "seq_pdf");

            migrationBuilder.CreateTable(
                name: "pdf_render_task",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    business_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    business_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    template_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    template_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    template_version_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    request_json = table.Column<string>(type: "ntext", nullable: true),
                    output_file_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    output_relative_path = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    error_message = table.Column<string>(type: "ntext", nullable: true),
                    render_milliseconds = table.Column<int>(type: "int", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pdf_render_task_pk", x => x.Id);
                },
                comment: "pdf render task");

            migrationBuilder.CreateTable(
                name: "pdf_template",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true, defaultValue: "Y", comment: "Y = active "),
                    template_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    template_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    branch_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    branch_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remark = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pdf_template_pk", x => x.Id);
                },
                comment: "pdf template");

            migrationBuilder.CreateTable(
                name: "pdf_template_version",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    template_pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, comment: "related template pk"),
                    version_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sort_no = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    template_path = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "the path of the template file"),
                    is_published = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true, defaultValue: "Y", comment: "Y = published "),
                    published_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    remark = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pdf_template_version_pk", x => x.Id);
                },
                comment: "pdf template version");

            migrationBuilder.CreateIndex(
                name: "IX_pdf_render_task_business_table_business_pk_CreationTime",
                table: "pdf_render_task",
                columns: new[] { "business_table", "business_pk", "CreationTime" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "IX_pdf_render_task_pk",
                table: "pdf_render_task",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_pdf_render_task_template_code_status_CreationTime",
                table: "pdf_render_task",
                columns: new[] { "template_code", "status", "CreationTime" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "IX_pdf_template_pk",
                table: "pdf_template",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_pdf_template_template_code_branch_pk_is_active",
                table: "pdf_template",
                columns: new[] { "template_code", "branch_pk", "is_active" });

            migrationBuilder.CreateIndex(
                name: "IX_pdf_template_version_pk",
                table: "pdf_template_version",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_pdf_template_version_template_pk_is_published_sort_no",
                table: "pdf_template_version",
                columns: new[] { "template_pk", "is_published", "sort_no" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "IX_pdf_template_version_template_pk_version_no",
                table: "pdf_template_version",
                columns: new[] { "template_pk", "version_no" },
                unique: true,
                filter: "[template_pk] IS NOT NULL AND [version_no] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pdf_render_task");

            migrationBuilder.DropTable(
                name: "pdf_template");

            migrationBuilder.DropTable(
                name: "pdf_template_version");

            migrationBuilder.DropSequence(
                name: "seq_pdf");
        }
    }
}
