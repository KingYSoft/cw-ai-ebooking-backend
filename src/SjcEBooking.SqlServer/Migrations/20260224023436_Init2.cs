using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "currency",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    is_system = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    symbol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    desc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "1=Deleted"),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Deleter User"),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Deletion Time")
                },
                constraints: table =>
                {
                    table.PrimaryKey("currency_pk", x => x.Id);
                },
                comment: "货币");

            migrationBuilder.CreateTable(
                name: "package_type",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("package_type_pk", x => x.Id);
                },
                comment: "package type");

            migrationBuilder.CreateTable(
                name: "service_level",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("service_level_pk", x => x.Id);
                },
                comment: "service level");

            migrationBuilder.CreateIndex(
                name: "currency_idx99",
                table: "currency",
                column: "IsDeleted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "currency");

            migrationBuilder.DropTable(
                name: "package_type");

            migrationBuilder.DropTable(
                name: "service_level");
        }
    }
}
