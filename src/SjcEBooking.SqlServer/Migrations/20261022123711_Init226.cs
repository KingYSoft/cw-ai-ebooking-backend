using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init226 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "baiwang_invoice_transport",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    baiwang_invoice_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transport_sequence = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    transport_departure = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transport_arrive = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transport_tool_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transport_tool_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transport_goods_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("baiwang_invoice_transport_pk", x => x.Id);
                },
                comment: "baiwang invoice transport");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_transport_baiwang_invoice_pk",
                table: "baiwang_invoice_transport",
                column: "baiwang_invoice_pk");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_transport_is_cancelled",
                table: "baiwang_invoice_transport",
                column: "is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_transport_pk",
                table: "baiwang_invoice_transport",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_invoice_transport_transport_sequence",
                table: "baiwang_invoice_transport",
                column: "transport_sequence");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "baiwang_invoice_transport");
        }
    }
}
