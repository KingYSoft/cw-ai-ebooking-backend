using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init210 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "csl_con_booking",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    csl_consol = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    csl_booking = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("csl_con_booking_pk", x => x.Id);
                },
                comment: "ConBooking");

            migrationBuilder.CreateIndex(
                name: "IX_csl_con_booking_csl_booking",
                table: "csl_con_booking",
                column: "csl_booking");

            migrationBuilder.CreateIndex(
                name: "IX_csl_con_booking_csl_consol",
                table: "csl_con_booking",
                column: "csl_consol");

            migrationBuilder.CreateIndex(
                name: "IX_csl_con_booking_pk",
                table: "csl_con_booking",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_csl_con_ship_booking_consol",
                table: "csl_con_booking",
                columns: new[] { "csl_booking", "csl_consol" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "csl_con_booking");
        }
    }
}
