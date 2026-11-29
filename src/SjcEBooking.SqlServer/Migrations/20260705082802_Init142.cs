using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init142 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ebooking_sys_user_warehouse",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    user_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_sys_user_warehouse_pk", x => x.Id);
                },
                comment: "ebooking user related warehouse");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_warehouse_pk",
                table: "ebooking_sys_user_warehouse",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_warehouse_user_pk",
                table: "ebooking_sys_user_warehouse",
                column: "user_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_warehouse_warehouse_pk",
                table: "ebooking_sys_user_warehouse",
                column: "warehouse_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_sys_user_warehouse");
        }
    }
}
