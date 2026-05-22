using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "ttl_transaction_lines_idx",
                table: "ttl_transaction_lines",
                newName: "IX_ttl_transaction_lines_pk");

            migrationBuilder.RenameIndex(
                name: "ttl_temp_lines_idx",
                table: "ttl_temp_lines",
                newName: "IX_ttl_temp_lines_pk");

            migrationBuilder.RenameIndex(
                name: "tth_transaction_header_idx",
                table: "tth_transaction_header",
                newName: "IX_tth_transaction_header_pk");

            migrationBuilder.RenameIndex(
                name: "sys_user_idx",
                table: "sys_user",
                newName: "IX_sys_user_pk");

            migrationBuilder.RenameIndex(
                name: "sys_dept_idx",
                table: "sys_dept",
                newName: "IX_sys_dept_pk");

            migrationBuilder.RenameIndex(
                name: "sys_company_idx",
                table: "sys_company",
                newName: "IX_sys_company_pk");

            migrationBuilder.RenameIndex(
                name: "sys_branch_idx",
                table: "sys_branch",
                newName: "IX_sys_branch_pk");

            migrationBuilder.RenameIndex(
                name: "shp_shipment_idx",
                table: "shp_shipment",
                newName: "IX_shp_shipment_pk");

            migrationBuilder.RenameIndex(
                name: "pac_job_packing_idx",
                table: "pac_job_packing",
                newName: "IX_pac_job_packing_pk");

            migrationBuilder.RenameIndex(
                name: "org_header_idx",
                table: "org_header",
                newName: "IX_org_header_pk");

            migrationBuilder.RenameIndex(
                name: "org_detail_idx",
                table: "org_detail",
                newName: "IX_org_detail_pk");

            migrationBuilder.RenameIndex(
                name: "org_contact_idx",
                table: "org_contact",
                newName: "IX_org_contact_pk");

            migrationBuilder.RenameIndex(
                name: "org_address_idx",
                table: "org_address",
                newName: "IX_org_address_pk");

            migrationBuilder.RenameIndex(
                name: "job_job_idx",
                table: "job_job",
                newName: "IX_job_job_pk");

            migrationBuilder.RenameIndex(
                name: "jch_job_charge_idx",
                table: "jch_job_charge",
                newName: "IX_jch_job_charge_pk");

            migrationBuilder.RenameIndex(
                name: "currency_idx99",
                table: "currency",
                newName: "IX_currency_IsDeleted");

            migrationBuilder.RenameIndex(
                name: "ctr_container_idx",
                table: "ctr_container",
                newName: "IX_ctr_container_pk");

            migrationBuilder.RenameIndex(
                name: "csl_con_ship_idx",
                table: "csl_con_ship",
                newName: "IX_csl_con_ship_pk");

            migrationBuilder.RenameIndex(
                name: "con_consol_idx",
                table: "con_consol",
                newName: "IX_con_consol_pk");

            migrationBuilder.RenameIndex(
                name: "add_job_address_idx",
                table: "add_job_address",
                newName: "IX_add_job_address_pk");

            migrationBuilder.AlterTable(
                name: "currency",
                comment: "currency",
                oldComment: "货币");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "atd_mapping_port_code",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");

            migrationBuilder.CreateTable(
                name: "dic_charge_code",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    language_description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    is_active = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true, defaultValue: "Y"),
                    type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    margin = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    tax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    with_hoilding = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    calculator = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    print_sequence = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("dic_charge_code_pk", x => x.Id);
                },
                comment: "dic charge code");

            migrationBuilder.CreateTable(
                name: "pub_holiday",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<string>(type: "nvarchar(max)", nullable: true, defaultValue: "Y"),
                    country_code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pub_date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    leave_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    local_leave_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pub_holiday_pk", x => x.Id);
                },
                comment: "publick holiday");

            migrationBuilder.CreateIndex(
                name: "IX_tak_ship_business_details_pk",
                table: "tak_ship_business_details",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_tak_ship_business_pk",
                table: "tak_ship_business",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_group_user_pk",
                table: "sys_group_user",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_group_permission_name_pk",
                table: "sys_group_permission_name",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_group_permission_pk",
                table: "sys_group_permission",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_group_pk",
                table: "sys_group",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_sys_company_announcement_pk",
                table: "sys_company_announcement",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_service_level_pk",
                table: "service_level",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_rl_port_code_pk",
                table: "rl_port_code",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_po_sub_line_pk",
                table: "po_sub_line",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_po_line_pk",
                table: "po_line",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_po_head_pk",
                table: "po_head",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_package_type_pk",
                table: "package_type",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_job_po_pk",
                table: "job_po",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_job_notes_pk",
                table: "job_notes",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_job_logs_pk",
                table: "job_logs",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_job_event_task_pk",
                table: "job_event_task",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_job_event_status_pk",
                table: "job_event_status",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_job_e_docs_pk",
                table: "job_e_docs",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_job_doc_data_pk",
                table: "job_doc_data",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_dsn_notice_pk",
                table: "dsn_notice",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_dic_notice_type_kind_pk",
                table: "dic_notice_type_kind",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_dic_event_code_pk",
                table: "dic_event_code",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_currency_pk",
                table: "currency",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_conf_notice_trigger_pk",
                table: "conf_notice_trigger",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_atd_mapping_port_code_pk",
                table: "atd_mapping_port_code",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_dic_charge_code_pk",
                table: "dic_charge_code",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_pub_holiday_pk",
                table: "pub_holiday",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dic_charge_code");

            migrationBuilder.DropTable(
                name: "pub_holiday");

            migrationBuilder.DropIndex(
                name: "IX_tak_ship_business_details_pk",
                table: "tak_ship_business_details");

            migrationBuilder.DropIndex(
                name: "IX_tak_ship_business_pk",
                table: "tak_ship_business");

            migrationBuilder.DropIndex(
                name: "IX_sys_group_user_pk",
                table: "sys_group_user");

            migrationBuilder.DropIndex(
                name: "IX_sys_group_permission_name_pk",
                table: "sys_group_permission_name");

            migrationBuilder.DropIndex(
                name: "IX_sys_group_permission_pk",
                table: "sys_group_permission");

            migrationBuilder.DropIndex(
                name: "IX_sys_group_pk",
                table: "sys_group");

            migrationBuilder.DropIndex(
                name: "IX_sys_company_announcement_pk",
                table: "sys_company_announcement");

            migrationBuilder.DropIndex(
                name: "IX_service_level_pk",
                table: "service_level");

            migrationBuilder.DropIndex(
                name: "IX_rl_port_code_pk",
                table: "rl_port_code");

            migrationBuilder.DropIndex(
                name: "IX_po_sub_line_pk",
                table: "po_sub_line");

            migrationBuilder.DropIndex(
                name: "IX_po_line_pk",
                table: "po_line");

            migrationBuilder.DropIndex(
                name: "IX_po_head_pk",
                table: "po_head");

            migrationBuilder.DropIndex(
                name: "IX_package_type_pk",
                table: "package_type");

            migrationBuilder.DropIndex(
                name: "IX_job_po_pk",
                table: "job_po");

            migrationBuilder.DropIndex(
                name: "IX_job_notes_pk",
                table: "job_notes");

            migrationBuilder.DropIndex(
                name: "IX_job_logs_pk",
                table: "job_logs");

            migrationBuilder.DropIndex(
                name: "IX_job_event_task_pk",
                table: "job_event_task");

            migrationBuilder.DropIndex(
                name: "IX_job_event_status_pk",
                table: "job_event_status");

            migrationBuilder.DropIndex(
                name: "IX_job_e_docs_pk",
                table: "job_e_docs");

            migrationBuilder.DropIndex(
                name: "IX_job_doc_data_pk",
                table: "job_doc_data");

            migrationBuilder.DropIndex(
                name: "IX_dsn_notice_pk",
                table: "dsn_notice");

            migrationBuilder.DropIndex(
                name: "IX_dic_notice_type_kind_pk",
                table: "dic_notice_type_kind");

            migrationBuilder.DropIndex(
                name: "IX_dic_event_code_pk",
                table: "dic_event_code");

            migrationBuilder.DropIndex(
                name: "IX_currency_pk",
                table: "currency");

            migrationBuilder.DropIndex(
                name: "IX_conf_notice_trigger_pk",
                table: "conf_notice_trigger");

            migrationBuilder.DropIndex(
                name: "IX_atd_mapping_port_code_pk",
                table: "atd_mapping_port_code");

            migrationBuilder.RenameIndex(
                name: "IX_ttl_transaction_lines_pk",
                table: "ttl_transaction_lines",
                newName: "ttl_transaction_lines_idx");

            migrationBuilder.RenameIndex(
                name: "IX_ttl_temp_lines_pk",
                table: "ttl_temp_lines",
                newName: "ttl_temp_lines_idx");

            migrationBuilder.RenameIndex(
                name: "IX_tth_transaction_header_pk",
                table: "tth_transaction_header",
                newName: "tth_transaction_header_idx");

            migrationBuilder.RenameIndex(
                name: "IX_sys_user_pk",
                table: "sys_user",
                newName: "sys_user_idx");

            migrationBuilder.RenameIndex(
                name: "IX_sys_dept_pk",
                table: "sys_dept",
                newName: "sys_dept_idx");

            migrationBuilder.RenameIndex(
                name: "IX_sys_company_pk",
                table: "sys_company",
                newName: "sys_company_idx");

            migrationBuilder.RenameIndex(
                name: "IX_sys_branch_pk",
                table: "sys_branch",
                newName: "sys_branch_idx");

            migrationBuilder.RenameIndex(
                name: "IX_shp_shipment_pk",
                table: "shp_shipment",
                newName: "shp_shipment_idx");

            migrationBuilder.RenameIndex(
                name: "IX_pac_job_packing_pk",
                table: "pac_job_packing",
                newName: "pac_job_packing_idx");

            migrationBuilder.RenameIndex(
                name: "IX_org_header_pk",
                table: "org_header",
                newName: "org_header_idx");

            migrationBuilder.RenameIndex(
                name: "IX_org_detail_pk",
                table: "org_detail",
                newName: "org_detail_idx");

            migrationBuilder.RenameIndex(
                name: "IX_org_contact_pk",
                table: "org_contact",
                newName: "org_contact_idx");

            migrationBuilder.RenameIndex(
                name: "IX_org_address_pk",
                table: "org_address",
                newName: "org_address_idx");

            migrationBuilder.RenameIndex(
                name: "IX_job_job_pk",
                table: "job_job",
                newName: "job_job_idx");

            migrationBuilder.RenameIndex(
                name: "IX_jch_job_charge_pk",
                table: "jch_job_charge",
                newName: "jch_job_charge_idx");

            migrationBuilder.RenameIndex(
                name: "IX_currency_IsDeleted",
                table: "currency",
                newName: "currency_idx99");

            migrationBuilder.RenameIndex(
                name: "IX_ctr_container_pk",
                table: "ctr_container",
                newName: "ctr_container_idx");

            migrationBuilder.RenameIndex(
                name: "IX_csl_con_ship_pk",
                table: "csl_con_ship",
                newName: "csl_con_ship_idx");

            migrationBuilder.RenameIndex(
                name: "IX_con_consol_pk",
                table: "con_consol",
                newName: "con_consol_idx");

            migrationBuilder.RenameIndex(
                name: "IX_add_job_address_pk",
                table: "add_job_address",
                newName: "add_job_address_idx");

            migrationBuilder.AlterTable(
                name: "currency",
                comment: "货币",
                oldComment: "currency");

            migrationBuilder.AlterColumn<string>(
                name: "pk",
                table: "atd_mapping_port_code",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "NEWID()",
                comment: "GUID PK",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "NEWID()",
                oldComment: "GUID PK");
        }
    }
}
