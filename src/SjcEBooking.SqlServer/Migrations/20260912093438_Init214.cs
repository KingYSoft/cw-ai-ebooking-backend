using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init214 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ebooking_job_doc_data",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    housebill_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    masterbill_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bill_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    doc_data_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    shipper_name_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    shipper_address1 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    shipper_address2 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    shipper_address3 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    shipper_address_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    shipper_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_contact_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    consignee_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    consignee_name_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    consignee_address_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    consignee_address1 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    consignee_address2 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    consignee_address3 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    consignee_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_contact_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    np1_address_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    np1_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np1_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    np1_address1 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    np1_address2 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    np1_address3 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    np1_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np1_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np1_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np1_country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np1_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np1_email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np1_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np1_fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np2_address_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    np2_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np2_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    np2_address1 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    np2_address2 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    np2_address3 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    np2_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np2_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np2_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np2_country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np2_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np2_email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np2_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    np2_fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_agent_name_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    delivery_agent_address_desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    delivery_agent_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_agent_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    delivery_agent_address1 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    delivery_agent_address2 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    delivery_agent_address3 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    delivery_agent_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_agent_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_agent_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_agent_country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_agent_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_agent_email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_agent_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_agent_fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    origin_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    origin_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    destination_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    destination_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    place_of_receipt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    place_of_receipt_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_loading = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_loading_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_discharge = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_discharge_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    place_of_delivery = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    place_of_delivery_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    vessel_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    voyage_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    flight_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    freight_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    inco_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    iata_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    account_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ref_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sci = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dv_carriage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    dv_customs = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    number_of_copy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    number_of_original = table.Column<int>(type: "int", nullable: true),
                    is_rated = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_agreed = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    place_of_issue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    place_of_issue_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    issue_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    pay_at = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    goods_description = table.Column<string>(type: "ntext", nullable: true),
                    marks_nos = table.Column<string>(type: "ntext", nullable: true),
                    no_of_package_desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    gross_weight_desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    cbm_desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    cargo_value_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    cargo_value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    additional_value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    additional_value_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    remarks = table.Column<string>(type: "ntext", nullable: true),
                    service_level = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    delivery_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    eta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    etd = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    on_board_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wooden = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    wooden_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    say_total = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    as_agent_option = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    as_agent_detail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_load_and_count = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    fcr_date_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    fcr_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    charge_line_desc = table.Column<string>(type: "ntext", nullable: true),
                    default_template_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    feeder = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    voy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("ebooking_job_doc_data_pk", x => x.Id);
                },
                comment: "ebooking job doc data");

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_job_doc_data_parent_table_related_key",
                table: "ebooking_job_doc_data",
                columns: new[] { "parent_table", "related_key" });

            migrationBuilder.CreateIndex(
                name: "IX_ebooking_job_doc_data_pk",
                table: "ebooking_job_doc_data",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ebooking_job_doc_data");
        }
    }
}
