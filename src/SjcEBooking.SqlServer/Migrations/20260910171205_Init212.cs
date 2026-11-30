using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init212 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ebooking_party_relation_is_active",
                table: "ebooking_party_relation");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "ebooking_party_relation");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "ebooking_party_relation");

            migrationBuilder.DropColumn(
                name: "create_user",
                table: "ebooking_party_relation");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "ebooking_party_relation");

            migrationBuilder.DropColumn(
                name: "last_modify_user",
                table: "ebooking_party_relation");

            migrationBuilder.AlterTable(
                name: "ebooking_party_relation",
                comment: "ebooking party relation",
                oldComment: "jch charge template line");

            migrationBuilder.CreateTable(
                name: "ebooking_party_role",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "ntext", nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false),
                    relation_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_party_role_pk", x => x.Id);
                },
                comment: "ebooking party role");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_role_is_active",
                table: "ebooking_party_role",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_role_pk",
                table: "ebooking_party_role",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_role_relation_pk",
                table: "ebooking_party_role",
                column: "relation_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_party_role");

            migrationBuilder.AlterTable(
                name: "ebooking_party_relation",
                comment: "jch charge template line",
                oldComment: "ebooking party relation");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "ebooking_party_relation",
                type: "datetime2",
                nullable: true,
                comment: "Last Modification Time");

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "ebooking_party_relation",
                type: "bigint",
                nullable: true,
                comment: "LastModifier User");

            migrationBuilder.AddColumn<string>(
                name: "create_user",
                table: "ebooking_party_relation",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "is_active",
                table: "ebooking_party_relation",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "last_modify_user",
                table: "ebooking_party_relation",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_relation_is_active",
                table: "ebooking_party_relation",
                column: "is_active");
        }
    }
}
