using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init234 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "whs_delivery_dock",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_delivery_port",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_delivery_port_pk",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "whs_delivery_type",
                table: "whs_outbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "whs_delivery_dock",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    delivery_port_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dock_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dock_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_delivery_dock_pk", x => x.Id);
                },
                comment: "delivery dock");

            migrationBuilder.CreateTable(
                name: "whs_delivery_port",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    port_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    branch_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dept_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    company_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_delivery_port_pk", x => x.Id);
                },
                comment: "delivery port");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_dock_delivery_port_pk",
                table: "whs_delivery_dock",
                column: "delivery_port_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_dock_is_active",
                table: "whs_delivery_dock",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_dock_pk",
                table: "whs_delivery_dock",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_port_is_active",
                table: "whs_delivery_port",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_port_pk",
                table: "whs_delivery_port",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_delivery_dock");

            migrationBuilder.DropTable(
                name: "whs_delivery_port");

            migrationBuilder.DropColumn(
                name: "whs_delivery_dock",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "whs_delivery_port",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "whs_delivery_port_pk",
                table: "whs_outbound");

            migrationBuilder.DropColumn(
                name: "whs_delivery_type",
                table: "whs_outbound");
        }
    }
}
