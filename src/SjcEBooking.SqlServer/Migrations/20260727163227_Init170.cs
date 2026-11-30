using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init170 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "baiwang_account",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    branch_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    department_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    company_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    company_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    company_tax_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    digital_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    base_url = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    app_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    app_secret = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    user_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    password = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_auth_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    salt_value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    callback_url = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_production = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    simulated_tax_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("baiwang_account_pk", x => x.Id);
                },
                comment: "baiwang account");

            migrationBuilder.CreateTable(
                name: "org_bank_mapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    org_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bank_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("org_bank_mapping_pk", x => x.Id);
                },
                comment: "org bank mapping");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_account_is_active",
                table: "baiwang_account",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_account_is_production",
                table: "baiwang_account",
                column: "is_production");

            migrationBuilder.CreateIndex(
                name: "IX_baiwang_account_pk",
                table: "baiwang_account",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_org_bank_mapping_bank_code",
                table: "org_bank_mapping",
                column: "bank_code");

            migrationBuilder.CreateIndex(
                name: "IX_org_bank_mapping_org_code",
                table: "org_bank_mapping",
                column: "org_code");

            migrationBuilder.CreateIndex(
                name: "IX_org_bank_mapping_pk",
                table: "org_bank_mapping",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "baiwang_account");

            migrationBuilder.DropTable(
                name: "org_bank_mapping");
        }
    }
}
