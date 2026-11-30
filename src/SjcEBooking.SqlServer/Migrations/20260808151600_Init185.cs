using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init185 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "whs_order_address",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    wso_order_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    wso_sequence = table.Column<string>(type: "nvarchar(max)", nullable: true, defaultValue: "0"),
                    wso_address_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_source_address_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_source_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_address_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_attn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_address_desc = table.Column<string>(type: "ntext", nullable: true),
                    wso_address1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_address2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_address3 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_postal_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_country_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_tel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_mobile = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_ein_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_vat_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_usci = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wso_gov_reg_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_order_address_pk", x => x.Id);
                },
                comment: "whs order address");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_address_pk",
                table: "whs_order_address",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_order_address_wso_is_active",
                table: "whs_order_address",
                column: "wso_is_active");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_order_address");
        }
    }
}
