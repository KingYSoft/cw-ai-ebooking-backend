using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init31 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "doc_cut_off",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "port_cargo_cut_off",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "so_confirm",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vgm_cut_off",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "consignee_address_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "consignee_contact_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "consignee_name_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "delivery_agent_address_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "delivery_agent_name_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "np1_address_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "np2_address_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "place_of_delivery_name",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "place_of_receipt_name",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "port_of_discharge_name",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "port_of_loading_name",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shipper_address_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shipper_contact_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shipper_name_desc",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_cut_off",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "port_cargo_cut_off",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "so_confirm",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vgm_cut_off",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "doc_cut_off",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "port_cargo_cut_off",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "so_confirm",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "vgm_cut_off",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "consignee_address_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "consignee_contact_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "consignee_name_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "delivery_agent_address_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "delivery_agent_name_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "np1_address_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "np2_address_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "place_of_delivery_name",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "place_of_receipt_name",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "port_of_discharge_name",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "port_of_loading_name",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "shipper_address_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "shipper_contact_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "shipper_name_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_cut_off",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "port_cargo_cut_off",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "so_confirm",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "vgm_cut_off",
                table: "bkg_booking");
        }
    }
}
