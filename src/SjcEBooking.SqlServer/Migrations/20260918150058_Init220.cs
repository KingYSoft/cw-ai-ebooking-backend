using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init220 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sys_user_recent_item",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    user_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ref_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    last_visited_time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_user_recent_item_pk", x => x.Id);
                },
                comment: "user recent item");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_recent_item_pk",
                table: "sys_user_recent_item",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_recent_item_user_parent_visited",
                table: "sys_user_recent_item",
                columns: new[] { "user_key", "parent_table", "last_visited_time", "Id" },
                descending: new[] { false, false, true, true })
                .Annotation("SqlServer:Include", new[] { "pk", "related_key" });

            migrationBuilder.CreateIndex(
                name: "UX_sys_user_recent_item_user_related_parent",
                table: "sys_user_recent_item",
                columns: new[] { "user_key", "related_key", "parent_table" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sys_user_recent_item");
        }
    }
}
