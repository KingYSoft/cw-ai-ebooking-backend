using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init215 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ebooking_party_group",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    role_type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("ebooking_party_group_pk", x => x.Id);
                },
                comment: "ebooking party group");

            migrationBuilder.CreateTable(
                name: "ebooking_party_group_link",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    agent_group_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_group_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_group_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_party_group_link_pk", x => x.Id);
                },
                comment: "ebooking user party group");

            migrationBuilder.CreateTable(
                name: "ebooking_party_group_org",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    group_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_party_group_org_pk", x => x.Id);
                },
                comment: "ebooking user party group");

            migrationBuilder.CreateTable(
                name: "ebooking_sys_user_party_group",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    user_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    group_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_sys_user_party_group_pk", x => x.Id);
                },
                comment: "ebooking user party group");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_code",
                table: "ebooking_party_group",
                column: "code");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_pk",
                table: "ebooking_party_group",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_role_type",
                table: "ebooking_party_group",
                column: "role_type");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_link_agent_group_pk",
                table: "ebooking_party_group_link",
                column: "agent_group_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_link_consignee_group_pk",
                table: "ebooking_party_group_link",
                column: "consignee_group_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_link_pk",
                table: "ebooking_party_group_link",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_link_shipper_group_pk",
                table: "ebooking_party_group_link",
                column: "shipper_group_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_org_group_pk",
                table: "ebooking_party_group_org",
                column: "group_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_org_org_header_pk",
                table: "ebooking_party_group_org",
                column: "org_header_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_group_org_pk",
                table: "ebooking_party_group_org",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_party_group_group_pk",
                table: "ebooking_sys_user_party_group",
                column: "group_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_party_group_pk",
                table: "ebooking_sys_user_party_group",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_party_group_user_pk",
                table: "ebooking_sys_user_party_group",
                column: "user_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_party_group");

            migrationBuilder.DropTable(
                name: "ebooking_party_group_link");

            migrationBuilder.DropTable(
                name: "ebooking_party_group_org");

            migrationBuilder.DropTable(
                name: "ebooking_sys_user_party_group");
        }
    }
}
