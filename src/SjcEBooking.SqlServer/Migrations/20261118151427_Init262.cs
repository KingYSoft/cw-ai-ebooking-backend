using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init262 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "jch_charge_template_map",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    template_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    company_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    branch_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dept_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_public = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("jch_charge_template_map_pk", x => x.Id);
                },
                comment: "jch charge template map");

            migrationBuilder.CreateIndex(
                name: "IX_jch_charge_template_map_dept_pk",
                table: "jch_charge_template_map",
                column: "dept_pk");

            migrationBuilder.CreateIndex(
                name: "IX_jch_charge_template_map_is_public",
                table: "jch_charge_template_map",
                column: "is_public");

            migrationBuilder.CreateIndex(
                name: "IX_jch_charge_template_map_pk",
                table: "jch_charge_template_map",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_jch_charge_template_map_template_pk",
                table: "jch_charge_template_map",
                column: "template_pk");

            migrationBuilder.CreateIndex(
                name: "IX_jch_charge_template_map_template_pk_dept_pk",
                table: "jch_charge_template_map",
                columns: new[] { "template_pk", "dept_pk" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "jch_charge_template_map");
        }
    }
}
