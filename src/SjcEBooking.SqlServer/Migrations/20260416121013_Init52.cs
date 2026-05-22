using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init52 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "branch_logo",
                table: "sys_branch",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "invoice_logo",
                table: "sys_branch",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_org_header_org_is_active",
                table: "org_header",
                column: "org_is_active");

            migrationBuilder.CreateIndex(
                name: "IX_org_header_org_is_consignee",
                table: "org_header",
                column: "org_is_consignee");

            migrationBuilder.CreateIndex(
                name: "IX_org_header_org_is_consignor",
                table: "org_header",
                column: "org_is_consignor");

            migrationBuilder.CreateIndex(
                name: "IX_org_detail_is_active",
                table: "org_detail",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_org_detail_org_header",
                table: "org_detail",
                column: "org_header");

            migrationBuilder.CreateIndex(
                name: "IX_org_contact_is_active",
                table: "org_contact",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_org_contact_org_header",
                table: "org_contact",
                column: "org_header");

            migrationBuilder.CreateIndex(
                name: "IX_org_address_is_active",
                table: "org_address",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_org_address_org_header",
                table: "org_address",
                column: "org_header");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_org_header_org_is_active",
                table: "org_header");

            migrationBuilder.DropIndex(
                name: "IX_org_header_org_is_consignee",
                table: "org_header");

            migrationBuilder.DropIndex(
                name: "IX_org_header_org_is_consignor",
                table: "org_header");

            migrationBuilder.DropIndex(
                name: "IX_org_detail_is_active",
                table: "org_detail");

            migrationBuilder.DropIndex(
                name: "IX_org_detail_org_header",
                table: "org_detail");

            migrationBuilder.DropIndex(
                name: "IX_org_contact_is_active",
                table: "org_contact");

            migrationBuilder.DropIndex(
                name: "IX_org_contact_org_header",
                table: "org_contact");

            migrationBuilder.DropIndex(
                name: "IX_org_address_is_active",
                table: "org_address");

            migrationBuilder.DropIndex(
                name: "IX_org_address_org_header",
                table: "org_address");

            migrationBuilder.DropColumn(
                name: "branch_logo",
                table: "sys_branch");

            migrationBuilder.DropColumn(
                name: "invoice_logo",
                table: "sys_branch");
        }
    }
}
