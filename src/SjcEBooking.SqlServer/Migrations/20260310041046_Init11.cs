using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "job_e_docs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    file_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    file_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    file_path = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ref_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    received_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_e_docs_pk", x => x.Id);
                },
                comment: "edoc");

            migrationBuilder.CreateTable(
                name: "job_logs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    event_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    event_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    event_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    posted_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    reference = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    event_details = table.Column<string>(type: "ntext", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_logs_pk", x => x.Id);
                },
                comment: "logs");

            migrationBuilder.CreateTable(
                name: "job_notes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "description"),
                    text = table.Column<string>(type: "ntext", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_notes_pk", x => x.Id);
                },
                comment: "notes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "job_e_docs");

            migrationBuilder.DropTable(
                name: "job_logs");

            migrationBuilder.DropTable(
                name: "job_notes");
        }
    }
}
