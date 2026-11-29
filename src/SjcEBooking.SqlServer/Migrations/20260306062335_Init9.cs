using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "t_background_job_info",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    exec_env = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_abandoned = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    job_args = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    job_type = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    last_try_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    next_try_time = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    priority = table.Column<int>(type: "int", nullable: false, defaultValue: 15),
                    try_count = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("t_background_job_info_pk", x => x.Id);
                },
                comment: "background job");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "t_background_job_info");
        }
    }
}
