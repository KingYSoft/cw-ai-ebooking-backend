using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationCarrierPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_org_header_active_shipping_line_code",
                table: "org_header",
                columns: new[] { "org_is_active", "org_is_shipping_line", "org_code" })
                .Annotation("SqlServer:Include", new[] { "org_full_name" });

            migrationBuilder.CreateIndex(
                name: "IX_airlines_active_two_character_code",
                table: "airlines",
                columns: new[] { "is_active", "two_character_code" })
                .Annotation("SqlServer:Include", new[] { "airline_name1" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_org_header_active_shipping_line_code",
                table: "org_header");

            migrationBuilder.DropIndex(
                name: "IX_airlines_active_two_character_code",
                table: "airlines");
        }
    }
}
