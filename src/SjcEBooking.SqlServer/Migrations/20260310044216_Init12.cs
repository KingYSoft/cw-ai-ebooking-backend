using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "job_doc_data",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    housebill_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    masterbill_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bill_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    shipper_address1 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    shipper_address2 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    shipper_address3 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    shipper_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_postal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_contact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipper_fax = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    consignee_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    port_of_loading = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    port_of_discharge = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    place_of_delivery = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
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
                    number_of_original = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_rated = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_agreed = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    place_of_issue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    issue_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_doc_data_pk", x => x.Id);
                },
                comment: "job doc data");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "job_doc_data");
        }
    }
}
