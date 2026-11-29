using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init98 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sun_transaction",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    sun_status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_ledger = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_invoice_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    sun_invoice_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_billing_party = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_charge_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_shipment_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_parent_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sun_etd = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sun_transaction_pk", x => x.Id);
                },
                comment: "sun transaction");

            migrationBuilder.CreateIndex(
                name: "IX_sun_transaction_pk",
                table: "sun_transaction",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sun_transaction_sun_branch",
                table: "sun_transaction",
                column: "sun_branch");

            migrationBuilder.CreateIndex(
                name: "IX_sun_transaction_sun_ledger",
                table: "sun_transaction",
                column: "sun_ledger");

            migrationBuilder.CreateIndex(
                name: "IX_sun_transaction_sun_parent_id_sun_parent_table",
                table: "sun_transaction",
                columns: new[] { "sun_parent_id", "sun_parent_table" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sun_transaction");
        }
    }
}
