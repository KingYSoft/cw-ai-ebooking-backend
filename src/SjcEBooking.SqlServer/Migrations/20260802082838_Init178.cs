using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init178 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "sys_dept",
                table: "vat_charge_mapping",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "whs_warehouse",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    warehouse_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    short_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_type = table.Column<int>(type: "int", nullable: false),
                    country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    province = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    district = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    detail_address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    zip_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    customs_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    customs_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    contact_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    contact_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    contact_email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_warehouse_pk", x => x.Id);
                },
                comment: "whs warehouse");

            migrationBuilder.CreateTable(
                name: "whs_warehouse_dept",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    warehouse_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dept_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_warehouse_dept_pk", x => x.Id);
                },
                comment: "whs warehouse dept");

            migrationBuilder.CreateIndex(
                name: "IX_whs_warehouse_pk",
                table: "whs_warehouse",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_warehouse_dept_dept_pk",
                table: "whs_warehouse_dept",
                column: "dept_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_warehouse_dept_pk",
                table: "whs_warehouse_dept",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_warehouse_dept_warehouse_pk",
                table: "whs_warehouse_dept",
                column: "warehouse_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_warehouse");

            migrationBuilder.DropTable(
                name: "whs_warehouse_dept");

            migrationBuilder.DropColumn(
                name: "sys_dept",
                table: "vat_charge_mapping");
        }
    }
}
