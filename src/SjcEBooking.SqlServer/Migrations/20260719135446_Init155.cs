using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init155 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "wso_trade_type",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "whs_order_container",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    whs_order_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_cancel = table.Column<int>(type: "int", nullable: false),
                    container = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    count = table.Column<int>(type: "int", nullable: true, comment: "count"),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_order_container_pk", x => x.Id);
                },
                comment: "order container");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_container_is_cancel",
                table: "whs_order_container",
                column: "is_cancel");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_container_pk",
                table: "whs_order_container",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_container_whs_order_pk",
                table: "whs_order_container",
                column: "whs_order_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_order_container");

            migrationBuilder.DropColumn(
                name: "wso_trade_type",
                table: "whs_order");
        }
    }
}
