using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init248 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_party_relation");

            migrationBuilder.DropTable(
                name: "ebooking_party_role");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ebooking_party_relation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    agent_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    role_relation_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_party_relation_pk", x => x.Id);
                },
                comment: "ebooking party relation");

            migrationBuilder.CreateTable(
                name: "ebooking_party_role",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "ntext", nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_party_role_pk", x => x.Id);
                },
                comment: "ebooking party role");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_relation_pk",
                table: "ebooking_party_relation",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_relation_role_relation_pk",
                table: "ebooking_party_relation",
                column: "role_relation_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_role_is_active",
                table: "ebooking_party_role",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_role_pk",
                table: "ebooking_party_role",
                column: "pk");
        }
    }
}
