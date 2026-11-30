using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddUserRefreshToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sys_user_refresh_token",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    token_hash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    jwt_id = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    expires_time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    revoked_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    replaced_by_token_hash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    created_time = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    created_ip = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    revoked_ip = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("sys_user_refresh_token_pk", x => x.Id);
                },
                comment: "user refresh token");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_refresh_token_jwt_id",
                table: "sys_user_refresh_token",
                column: "jwt_id");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_refresh_token_token_hash",
                table: "sys_user_refresh_token",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_refresh_token_user_id_expires_time",
                table: "sys_user_refresh_token",
                columns: new[] { "user_id", "expires_time" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sys_user_refresh_token");
        }
    }
}
