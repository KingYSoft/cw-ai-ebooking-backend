using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init35 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "exchange_rate",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1 = Active"),
                    exrate_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    exrate_start = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    exrate_end = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    exrate_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    exrate_sys_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    exrate_org_header = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    exrate_buy_rate = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    exrate_sell_rate = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    exrate_is_system = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("exchange_rate_pk", x => x.Id);
                },
                comment: "exchange rate");

            migrationBuilder.CreateTable(
                name: "job_mawb",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1 = Active"),
                    mwb_prefix = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mwb_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mwb_is_borrowed = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    mwb_borrowed_from = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mwb_lend_to = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mwb_return_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mwb_sys_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mwb_sys_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mwb_con_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_mawb_pk", x => x.Id);
                },
                comment: "mawb");

            migrationBuilder.CreateTable(
                name: "tax_id",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "1 = Active"),
                    tax_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    tax_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax_extra_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax_country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax_vat_class = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax_system_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tax_id_pk", x => x.Id);
                },
                comment: "tax id");

            migrationBuilder.CreateIndex(
                name: "IX_exchange_rate_is_active",
                table: "exchange_rate",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_exchange_rate_pk",
                table: "exchange_rate",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_job_mawb_is_active",
                table: "job_mawb",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_job_mawb_pk",
                table: "job_mawb",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_tax_id_is_active",
                table: "tax_id",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_tax_id_pk",
                table: "tax_id",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "exchange_rate");

            migrationBuilder.DropTable(
                name: "job_mawb");

            migrationBuilder.DropTable(
                name: "tax_id");
        }
    }
}
