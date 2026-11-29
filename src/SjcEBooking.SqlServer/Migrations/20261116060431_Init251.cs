using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init251 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_shipper_relation");

            migrationBuilder.RenameColumn(
                name: "shipper_relation_pk",
                table: "ebooking_shipper_relation_user",
                newName: "shipper_org_header_pk");

            migrationBuilder.RenameIndex(
                name: "IX_ebooking_shipper_relation_user_shipper_relation_pk",
                table: "ebooking_shipper_relation_user",
                newName: "IX_ebooking_shipper_relation_user_shipper_org_header_pk");

            migrationBuilder.RenameColumn(
                name: "shipper_relation_pk",
                table: "ebooking_shipper_relation_consignee",
                newName: "shipper_org_header_pk");

            migrationBuilder.RenameIndex(
                name: "IX_ebooking_shipper_relation_consignee_shipper_relation_pk",
                table: "ebooking_shipper_relation_consignee",
                newName: "IX_ebooking_shipper_relation_consignee_shipper_org_header_pk");

            migrationBuilder.AlterTable(
                name: "ebooking_shipper_relation_user",
                comment: "ebooking shipper relation user",
                oldComment: "ebooking shipper relation");

            migrationBuilder.AlterTable(
                name: "ebooking_shipper_relation_consignee",
                comment: "ebooking shipper relation consignee",
                oldComment: "ebooking shipper relation");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.RenameColumn(
                name: "shipper_org_header_pk",
                table: "ebooking_shipper_relation_user",
                newName: "shipper_relation_pk");

            migrationBuilder.RenameIndex(
                name: "IX_ebooking_shipper_relation_user_shipper_org_header_pk",
                table: "ebooking_shipper_relation_user",
                newName: "IX_ebooking_shipper_relation_user_shipper_relation_pk");

            migrationBuilder.RenameColumn(
                name: "shipper_org_header_pk",
                table: "ebooking_shipper_relation_consignee",
                newName: "shipper_relation_pk");

            migrationBuilder.RenameIndex(
                name: "IX_ebooking_shipper_relation_consignee_shipper_org_header_pk",
                table: "ebooking_shipper_relation_consignee",
                newName: "IX_ebooking_shipper_relation_consignee_shipper_relation_pk");

            migrationBuilder.AlterTable(
                name: "ebooking_shipper_relation_user",
                comment: "ebooking shipper relation",
                oldComment: "ebooking shipper relation user");

            migrationBuilder.AlterTable(
                name: "ebooking_shipper_relation_consignee",
                comment: "ebooking shipper relation",
                oldComment: "ebooking shipper relation consignee");

            migrationBuilder.CreateTable(
                name: "ebooking_shipper_relation",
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
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    shipper_org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_shipper_relation_pk", x => x.Id);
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
        }
    }
}
