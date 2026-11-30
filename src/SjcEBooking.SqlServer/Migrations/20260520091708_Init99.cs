using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init99 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "cbm",
                table: "con_cost",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "chargebale_weight",
                table: "con_cost",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "con_pk",
                table: "con_cost",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "container_count",
                table: "con_cost",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "gross_weight",
                table: "con_cost",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "home_sell_amount",
                table: "con_cost",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "job_pk",
                table: "con_cost",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sys_branch",
                table: "con_cost",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sys_department",
                table: "con_cost",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ts_sell_amount",
                table: "con_cost",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ts_sell_gst_amount",
                table: "con_cost",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "unit",
                table: "con_cost",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "unit_price",
                table: "con_cost",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "vat_charge_mapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    sys_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sys_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    charge_code_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    local_charge_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    commodity_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax_classification_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax_classification_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    tax_local_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    unit_local_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("vat_charge_mapping_pk", x => x.Id);
                },
                comment: "vat charge mapping");

            migrationBuilder.CreateIndex(
                name: "IX_con_cost_con_pk",
                table: "con_cost",
                column: "con_pk");

            migrationBuilder.CreateIndex(
                name: "IX_con_cost_job_pk",
                table: "con_cost",
                column: "job_pk");

            migrationBuilder.CreateIndex(
                name: "IX_vat_charge_mapping_charge_code_pk",
                table: "vat_charge_mapping",
                column: "charge_code_pk");

            migrationBuilder.CreateIndex(
                name: "IX_vat_charge_mapping_is_active",
                table: "vat_charge_mapping",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_vat_charge_mapping_pk",
                table: "vat_charge_mapping",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_vat_charge_mapping_sys_branch",
                table: "vat_charge_mapping",
                column: "sys_branch");

            migrationBuilder.CreateIndex(
                name: "IX_vat_charge_mapping_sys_company",
                table: "vat_charge_mapping",
                column: "sys_company");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "vat_charge_mapping");

            migrationBuilder.DropIndex(
                name: "IX_con_cost_con_pk",
                table: "con_cost");

            migrationBuilder.DropIndex(
                name: "IX_con_cost_job_pk",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "cbm",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "chargebale_weight",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "con_pk",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "container_count",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "gross_weight",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "home_sell_amount",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "job_pk",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "sys_branch",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "sys_department",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "ts_sell_amount",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "ts_sell_gst_amount",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "unit",
                table: "con_cost");

            migrationBuilder.DropColumn(
                name: "unit_price",
                table: "con_cost");
        }
    }
}
