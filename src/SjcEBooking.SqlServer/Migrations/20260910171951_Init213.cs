using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init213 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ebooking_party_role_relation_pk",
                table: "ebooking_party_role");

            migrationBuilder.DropColumn(
                name: "relation_pk",
                table: "ebooking_party_role");

            migrationBuilder.AddColumn<string>(
                name: "role_relation_pk",
                table: "ebooking_party_relation",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_relation_role_relation_pk",
                table: "ebooking_party_relation",
                column: "role_relation_pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ebooking_party_relation_role_relation_pk",
                table: "ebooking_party_relation");

            migrationBuilder.DropColumn(
                name: "role_relation_pk",
                table: "ebooking_party_relation");

            migrationBuilder.AddColumn<string>(
                name: "relation_pk",
                table: "ebooking_party_role",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_party_role_relation_pk",
                table: "ebooking_party_role",
                column: "relation_pk");
        }
    }
}
