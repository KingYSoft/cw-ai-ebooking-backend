using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init131 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_sys_user_refresh_token_user_id_expires_time",
                table: "sys_user_refresh_token");

            migrationBuilder.AddColumn<int>(
                name: "tenant_id",
                table: "sys_user_refresh_token",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_refresh_token_user_id_tenant_id_expires_time",
                table: "sys_user_refresh_token",
                columns: new[] { "user_id", "tenant_id", "expires_time" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_sys_user_refresh_token_user_id_tenant_id_expires_time",
                table: "sys_user_refresh_token");

            migrationBuilder.DropColumn(
                name: "tenant_id",
                table: "sys_user_refresh_token");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_refresh_token_user_id_expires_time",
                table: "sys_user_refresh_token",
                columns: new[] { "user_id", "expires_time" });
        }
    }
}
