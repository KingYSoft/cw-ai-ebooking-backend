using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddEbookingSystemQueryIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_org_header_active_full_name",
                table: "org_header",
                columns: new[] { "org_is_active", "org_full_name" })
                .Annotation("SqlServer:Include", new[] { "pk", "org_code" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_active_email_address_id",
                table: "ebooking_sys_user",
                columns: new[] { "is_active", "email_address", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_active_id",
                table: "ebooking_sys_user",
                columns: new[] { "is_active", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_active_login_name_id",
                table: "ebooking_sys_user",
                columns: new[] { "is_active", "login_name", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_email_address",
                table: "ebooking_sys_user",
                column: "email_address");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_user_login_name",
                table: "ebooking_sys_user",
                column: "login_name");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_group_active_code_id",
                table: "ebooking_sys_group",
                columns: new[] { "is_active", "code", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_sys_group_active_id",
                table: "ebooking_sys_group",
                columns: new[] { "is_active", "Id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_org_header_active_full_name",
                table: "org_header");

            migrationBuilder.DropIndex(
                name: "IX_ebooking_sys_user_active_email_address_id",
                table: "ebooking_sys_user");

            migrationBuilder.DropIndex(
                name: "IX_ebooking_sys_user_active_id",
                table: "ebooking_sys_user");

            migrationBuilder.DropIndex(
                name: "IX_ebooking_sys_user_active_login_name_id",
                table: "ebooking_sys_user");

            migrationBuilder.DropIndex(
                name: "IX_ebooking_sys_user_email_address",
                table: "ebooking_sys_user");

            migrationBuilder.DropIndex(
                name: "IX_ebooking_sys_user_login_name",
                table: "ebooking_sys_user");

            migrationBuilder.DropIndex(
                name: "IX_ebooking_sys_group_active_code_id",
                table: "ebooking_sys_group");

            migrationBuilder.DropIndex(
                name: "IX_ebooking_sys_group_active_id",
                table: "ebooking_sys_group");
        }
    }
}
