using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init211 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "role_type",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_agent_org_header_pk",
                table: "ebooking_bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_consignee_org_header_pk",
                table: "ebooking_bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_shipper_org_header_pk",
                table: "ebooking_bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ebooking_party_relation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false),
                    agent_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_party_relation_pk", x => x.Id);
                },
                comment: "jch charge template line");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_relation_is_active",
                table: "ebooking_party_relation",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_relation_pk",
                table: "ebooking_party_relation",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_party_relation");

            migrationBuilder.DropColumn(
                name: "role_type",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "bkg_agent_org_header_pk",
                table: "ebooking_bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_consignee_org_header_pk",
                table: "ebooking_bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_shipper_org_header_pk",
                table: "ebooking_bkg_booking");
        }
    }
}
