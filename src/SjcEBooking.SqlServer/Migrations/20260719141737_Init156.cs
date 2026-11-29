using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init156 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "is_cancel",
                table: "whs_order_container",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "whs_market_party",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    whs_market_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    party_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    company_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address_line1 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    address_line2 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    state_province = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    postal_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    full_address = table.Column<string>(type: "ntext", nullable: true),
                    contact_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    country_department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    telephone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    extension_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mobile = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    email2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    same_as_consignee = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    source_text = table.Column<string>(type: "ntext", nullable: true),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_market_party_pk", x => x.Id);
                },
                comment: "order market party");

            migrationBuilder.CreateTable(
                name: "whs_market_party_identifier",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    market_party_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    identifier_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    identifier_value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_primary = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_market_party_identifier_pk", x => x.Id);
                },
                comment: "market party identifier");

            migrationBuilder.CreateIndex(
                name: "IX_whs_market_party_is_active",
                table: "whs_market_party",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_whs_market_party_pk",
                table: "whs_market_party",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_market_party_same_as_consignee",
                table: "whs_market_party",
                column: "same_as_consignee");

            migrationBuilder.CreateIndex(
                name: "IX_whs_market_party_identifier_is_active",
                table: "whs_market_party_identifier",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_whs_market_party_identifier_is_primary",
                table: "whs_market_party_identifier",
                column: "is_primary");

            migrationBuilder.CreateIndex(
                name: "IX_whs_market_party_identifier_pk",
                table: "whs_market_party_identifier",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_market_party");

            migrationBuilder.DropTable(
                name: "whs_market_party_identifier");

            migrationBuilder.AlterColumn<int>(
                name: "is_cancel",
                table: "whs_order_container",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);
        }
    }
}
