using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init252 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "ebooking_shipper_relation_consignee");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "ebooking_shipper_relation_consignee");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "ebooking_shipper_relation_consignee");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "ebooking_shipper_relation_consignee");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "ebooking_shipper_relation_consignee");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "ebooking_shipper_relation_consignee");

            migrationBuilder.CreateTable(
                name: "ebooking_shipper_relation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    shipper_org_header_pk = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    shipper_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_shipper_relation_pk", x => x.Id);
                },
                comment: "ebooking shipper relation");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_is_active",
                table: "ebooking_shipper_relation",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_pk",
                table: "ebooking_shipper_relation",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_shipper_relation_shipper_org_header_pk_is_active",
                table: "ebooking_shipper_relation",
                columns: new[] { "shipper_org_header_pk", "is_active" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_shipper_relation");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "ebooking_shipper_relation_consignee",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()",
                comment: "Creation Time");

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "ebooking_shipper_relation_consignee",
                type: "bigint",
                nullable: true,
                comment: "Creator User");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "ebooking_shipper_relation_consignee",
                type: "datetime2",
                nullable: true,
                comment: "Last Modification Time");

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "ebooking_shipper_relation_consignee",
                type: "bigint",
                nullable: true,
                comment: "LastModifier User");

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "ebooking_shipper_relation_consignee",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "ebooking_shipper_relation_consignee",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
