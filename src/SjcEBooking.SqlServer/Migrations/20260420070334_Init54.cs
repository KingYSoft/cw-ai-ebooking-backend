using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init54 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "seq_approve");

            migrationBuilder.CreateTable(
                name: "job_approve",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    parent_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    parent_table_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1 = active, 0 = inactive"),
                    branch_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    request_unique_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    request_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    request_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    approve_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    approve_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    approve_status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    approve_remark = table.Column<string>(type: "ntext", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_approve_pk", x => x.Id);
                },
                comment: "job approve");

            migrationBuilder.CreateIndex(
                name: "IX_job_approve_is_active",
                table: "job_approve",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_job_approve_pk",
                table: "job_approve",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "job_approve");

            migrationBuilder.DropSequence(
                name: "seq_approve");
        }
    }
}
