using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init188 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "package_quantity",
                table: "whs_inventory",
                newName: "hold_package");

            migrationBuilder.AddColumn<decimal>(
                name: "package_quantity",
                table: "whs_outbound_item",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tth_matching_date",
                table: "ttl_transaction_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "jch_charge_template",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_cancelled = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ledger = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_code_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("jch_charge_template_pk", x => x.Id);
                },
                comment: "jch charge template");

            migrationBuilder.CreateTable(
                name: "jch_charge_template_line",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    charge_template_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    seq = table.Column<int>(type: "int", nullable: true),
                    charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    charge_desc = table.Column<string>(type: "ntext", nullable: true),
                    currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    unit_price = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    qty = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    vat_class = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    vat_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("jch_charge_template_line_pk", x => x.Id);
                },
                comment: "jch charge template line");

            migrationBuilder.CreateIndex(
                name: "IX_jch_charge_template_is_cancelled",
                table: "jch_charge_template",
                column: "is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_jch_charge_template_pk",
                table: "jch_charge_template",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_jch_charge_template_line_charge_template_pk",
                table: "jch_charge_template_line",
                column: "charge_template_pk");

            migrationBuilder.CreateIndex(
                name: "IX_jch_charge_template_line_pk",
                table: "jch_charge_template_line",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "jch_charge_template");

            migrationBuilder.DropTable(
                name: "jch_charge_template_line");

            migrationBuilder.DropColumn(
                name: "package_quantity",
                table: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "tth_matching_date",
                table: "ttl_transaction_lines");

            migrationBuilder.RenameColumn(
                name: "hold_package",
                table: "whs_inventory",
                newName: "package_quantity");
        }
    }
}
