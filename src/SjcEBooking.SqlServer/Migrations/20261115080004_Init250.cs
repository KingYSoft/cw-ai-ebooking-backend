using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init250 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ebooking_shipper_relation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    shipper_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("ebooking_shipper_relation_pk", x => x.Id);
                },
                comment: "ebooking shipper relation");

            migrationBuilder.CreateTable(
                name: "ebooking_shipper_relation_consignee",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    shipper_relation_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_shipper_relation_consignee_pk", x => x.Id);
                },
                comment: "ebooking shipper relation");

            migrationBuilder.CreateTable(
                name: "ebooking_shipper_relation_user",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    shipper_relation_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    user_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_shipper_relation_user_pk", x => x.Id);
                },
                comment: "ebooking shipper relation");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_code_is_active",
                table: "ebooking_shipper_relation",
                columns: new[] { "code", "is_active" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_pk",
                table: "ebooking_shipper_relation",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_shipper_org_header_pk_is_active",
                table: "ebooking_shipper_relation",
                columns: new[] { "shipper_org_header_pk", "is_active" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_consignee_consignee_org_header_pk",
                table: "ebooking_shipper_relation_consignee",
                column: "consignee_org_header_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_consignee_pk",
                table: "ebooking_shipper_relation_consignee",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_consignee_shipper_relation_pk",
                table: "ebooking_shipper_relation_consignee",
                column: "shipper_relation_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_user_pk",
                table: "ebooking_shipper_relation_user",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_user_shipper_relation_pk",
                table: "ebooking_shipper_relation_user",
                column: "shipper_relation_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_user_user_pk",
                table: "ebooking_shipper_relation_user",
                column: "user_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_shipper_relation");

            migrationBuilder.DropTable(
                name: "ebooking_shipper_relation_consignee");

            migrationBuilder.DropTable(
                name: "ebooking_shipper_relation_user");
        }
    }
}
