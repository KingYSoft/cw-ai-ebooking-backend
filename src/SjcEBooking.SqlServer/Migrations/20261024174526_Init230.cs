using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init230 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "parent_code",
                table: "sys_email",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ref_no",
                table: "sys_email",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ref_type",
                table: "sys_email",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "related_key",
                table: "sys_email",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_parent_code_related_key_ref_no",
                table: "sys_email",
                columns: new[] { "parent_code", "related_key", "ref_no" });

            migrationBuilder.CreateIndex(
                name: "IX_sys_email_parent_code_related_key_ref_no_ref_type",
                table: "sys_email",
                columns: new[] { "parent_code", "related_key", "ref_no", "ref_type" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_sys_email_parent_code_related_key_ref_no",
                table: "sys_email");

            migrationBuilder.DropIndex(
                name: "IX_sys_email_parent_code_related_key_ref_no_ref_type",
                table: "sys_email");

            migrationBuilder.DropColumn(
                name: "parent_code",
                table: "sys_email");

            migrationBuilder.DropColumn(
                name: "ref_no",
                table: "sys_email");

            migrationBuilder.DropColumn(
                name: "ref_type",
                table: "sys_email");

            migrationBuilder.DropColumn(
                name: "related_key",
                table: "sys_email");
        }
    }
}
