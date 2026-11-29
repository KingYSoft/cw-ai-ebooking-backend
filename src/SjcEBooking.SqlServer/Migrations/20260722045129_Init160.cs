using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init160 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sun_transaction_log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    sun_business_unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipment_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transcation_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    posting_header_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_success = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "1 = success"),
                    error_message = table.Column<string>(type: "ntext", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("sun_transaction_log_pk", x => x.Id);
                },
                comment: "sun transaction log");

            migrationBuilder.CreateIndex(
                name: "IX_sun_transaction_log_pk",
                table: "sun_transaction_log",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sun_transaction_log");
        }
    }
}
