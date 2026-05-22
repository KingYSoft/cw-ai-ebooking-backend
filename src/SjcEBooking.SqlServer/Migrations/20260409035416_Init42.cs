using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init42 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "shp_destination_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_discharge_port_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_load_port_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_origin_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_place_of_delivery_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_place_of_receipt_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "on_board_date",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "say_total",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wooden",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wooden_desc",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "shp_destination_name",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_discharge_port_name",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_load_port_name",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_origin_name",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_place_of_delivery_name",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_place_of_receipt_name",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "on_board_date",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "say_total",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "wooden",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "wooden_desc",
                table: "job_doc_data");
        }
    }
}
