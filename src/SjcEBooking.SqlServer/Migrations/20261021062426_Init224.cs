using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init224 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "whs_sys_dictionary_item",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    dict_type_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_name_en = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_name_local = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    short_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    parent_item_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sort_order = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    is_system = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_default = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_editable = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_deletable = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_selectable = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    applicable_module = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    applicable_trade_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_header_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    effective_from = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    effective_to = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    external_system_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    external_system_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    extra_json = table.Column<string>(type: "ntext", nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_sys_dictionary_item_pk", x => x.Id);
                },
                comment: "sys dictionary type item");

            migrationBuilder.CreateTable(
                name: "whs_sys_dictionary_type",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    dict_type_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dict_type_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    module_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    data_source = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_system = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    allow_custom_item = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    allow_disable = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    validation_config = table.Column<string>(type: "ntext", nullable: true),
                    extra_json = table.Column<string>(type: "ntext", nullable: true),
                    sort_order = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_sys_dictionary_type_pk", x => x.Id);
                },
                comment: "sys dictionary type");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_item_is_active",
                table: "whs_sys_dictionary_item",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_item_is_default",
                table: "whs_sys_dictionary_item",
                column: "is_default");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_item_is_deletable",
                table: "whs_sys_dictionary_item",
                column: "is_deletable");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_item_is_editable",
                table: "whs_sys_dictionary_item",
                column: "is_editable");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_item_is_selectable",
                table: "whs_sys_dictionary_item",
                column: "is_selectable");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_item_is_system",
                table: "whs_sys_dictionary_item",
                column: "is_system");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_item_pk",
                table: "whs_sys_dictionary_item",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_item_sort_order",
                table: "whs_sys_dictionary_item",
                column: "sort_order");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_type_allow_custom_item",
                table: "whs_sys_dictionary_type",
                column: "allow_custom_item");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_type_allow_disable",
                table: "whs_sys_dictionary_type",
                column: "allow_disable");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_type_is_active",
                table: "whs_sys_dictionary_type",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_type_is_system",
                table: "whs_sys_dictionary_type",
                column: "is_system");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_type_pk",
                table: "whs_sys_dictionary_type",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_sys_dictionary_type_sort_order",
                table: "whs_sys_dictionary_type",
                column: "sort_order");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_sys_dictionary_item");

            migrationBuilder.DropTable(
                name: "whs_sys_dictionary_type");
        }
    }
}
