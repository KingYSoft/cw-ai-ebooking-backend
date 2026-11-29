using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init232 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "whs_so_release_history",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    whs_order_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    release_version = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    document_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    release_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    release_by = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_latest = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    release_reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_so_release_history_pk", x => x.Id);
                },
                comment: "system email attachment");

            migrationBuilder.CreateIndex(
                name: "IX_whs_so_release_history_document_pk",
                table: "whs_so_release_history",
                column: "document_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_so_release_history_is_latest",
                table: "whs_so_release_history",
                column: "is_latest");

            migrationBuilder.CreateIndex(
                name: "IX_whs_so_release_history_pk",
                table: "whs_so_release_history",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_so_release_history_release_version",
                table: "whs_so_release_history",
                column: "release_version");

            migrationBuilder.CreateIndex(
                name: "IX_whs_so_release_history_whs_order_pk",
                table: "whs_so_release_history",
                column: "whs_order_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_so_release_history");
        }
    }
}
