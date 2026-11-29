using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init186 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "whs_doc_pk",
                table: "ebooking_whs_order_item",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "woi_hs_code",
                table: "ebooking_whs_order_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "hs code");

            migrationBuilder.AddColumn<string>(
                name: "wso_cfs_cut_off",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_si_cut_off",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_trade_type",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "baiwang_digital_account",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "百望数电账号，用于电子开发票");

            migrationBuilder.AddColumn<string>(
                name: "broker_id",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "commission_basis",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "country_code",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "departure_date",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "employment_date",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "home_branch",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "home_department",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "is_sales_rep",
                table: "ebooking_sys_user",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "last_logon_branch",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_logon_department",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "profile_photo",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "user_signature",
                table: "ebooking_sys_user",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ebooking_whs_order_address",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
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
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_whs_order_address_pk", x => x.Id);
                },
                comment: "whs order address");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_whs_order_address_pk",
                table: "ebooking_whs_order_address",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_whs_order_address_wso_is_active",
                table: "ebooking_whs_order_address",
                column: "wso_is_active");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_whs_order_address");

            migrationBuilder.DropColumn(
                name: "whs_doc_pk",
                table: "ebooking_whs_order_item");

            migrationBuilder.DropColumn(
                name: "woi_hs_code",
                table: "ebooking_whs_order_item");

            migrationBuilder.DropColumn(
                name: "wso_cfs_cut_off",
                table: "ebooking_whs_order");

            migrationBuilder.DropColumn(
                name: "wso_si_cut_off",
                table: "ebooking_whs_order");

            migrationBuilder.DropColumn(
                name: "wso_trade_type",
                table: "ebooking_whs_order");

            migrationBuilder.DropColumn(
                name: "baiwang_digital_account",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "broker_id",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "commission_basis",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "country_code",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "departure_date",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "employment_date",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "home_branch",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "home_department",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "is_sales_rep",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "last_logon_branch",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "last_logon_department",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "profile_photo",
                table: "ebooking_sys_user");

            migrationBuilder.DropColumn(
                name: "user_signature",
                table: "ebooking_sys_user");
        }
    }
}
