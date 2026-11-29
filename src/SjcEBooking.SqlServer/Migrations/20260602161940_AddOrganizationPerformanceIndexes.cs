using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_org_header_org_is_active_org_code",
                table: "org_header",
                columns: new[] { "org_is_active", "org_code" })
                .Annotation("SqlServer:Include", new[] { "pk", "org_full_name", "org_is_consignor", "org_is_consignee", "org_is_forwarder", "org_is_shipping_line" });

            migrationBuilder.CreateIndex(
                name: "IX_org_detail_org_header_is_active",
                table: "org_detail",
                columns: new[] { "org_header", "is_active" });

            migrationBuilder.CreateIndex(
                name: "IX_org_contact_org_header_is_active",
                table: "org_contact",
                columns: new[] { "org_header", "is_active" });

            migrationBuilder.CreateIndex(
                name: "IX_org_address_org_header_is_active_address_type",
                table: "org_address",
                columns: new[] { "org_header", "is_active", "address_type" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_org_header_org_is_active_org_code",
                table: "org_header");

            migrationBuilder.DropIndex(
                name: "IX_org_detail_org_header_is_active",
                table: "org_detail");

            migrationBuilder.DropIndex(
                name: "IX_org_contact_org_header_is_active",
                table: "org_contact");

            migrationBuilder.DropIndex(
                name: "IX_org_address_org_header_is_active_address_type",
                table: "org_address");
        }
    }
}
