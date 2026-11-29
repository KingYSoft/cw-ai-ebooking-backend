using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init247 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "doc_actual_chargeable",
                table: "job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_actual_chargeable_unit",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_actual_volume",
                table: "job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_actual_weight",
                table: "job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_additional_terms",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_booking_reference",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_cargo_ready",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_commodity",
                table: "job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_delivery_mode",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_freight_terms",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_goods_value",
                table: "job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_goods_value_currency",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_inco",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_insurance_currency",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_insurance_value",
                table: "job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_pack_type",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_pack_type_desc",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_po_number",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_release_type",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_service_level",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "doc_total_package_count",
                table: "job_doc_data",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_unit_of_volume",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_unit_of_weight",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_volume_weight",
                table: "job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_volume_weight_unit",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_actual_chargeable",
                table: "ebooking_job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_actual_chargeable_unit",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_actual_volume",
                table: "ebooking_job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_actual_weight",
                table: "ebooking_job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_additional_terms",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_booking_reference",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_cargo_ready",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_commodity",
                table: "ebooking_job_doc_data",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_delivery_mode",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_freight_terms",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_goods_value",
                table: "ebooking_job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_goods_value_currency",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_inco",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_insurance_currency",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_insurance_value",
                table: "ebooking_job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_pack_type",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_pack_type_desc",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_po_number",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_release_type",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_service_level",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "doc_total_package_count",
                table: "ebooking_job_doc_data",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_unit_of_volume",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_unit_of_weight",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "doc_volume_weight",
                table: "ebooking_job_doc_data",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "doc_volume_weight_unit",
                table: "ebooking_job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "doc_actual_chargeable",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_actual_chargeable_unit",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_actual_volume",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_actual_weight",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_additional_terms",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_booking_reference",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_cargo_ready",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_commodity",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_delivery_mode",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_freight_terms",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_goods_value",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_goods_value_currency",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_inco",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_insurance_currency",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_insurance_value",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_pack_type",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_pack_type_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_po_number",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_release_type",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_service_level",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_total_package_count",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_unit_of_volume",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_unit_of_weight",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_volume_weight",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_volume_weight_unit",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_actual_chargeable",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_actual_chargeable_unit",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_actual_volume",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_actual_weight",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_additional_terms",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_booking_reference",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_cargo_ready",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_commodity",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_delivery_mode",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_freight_terms",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_goods_value",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_goods_value_currency",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_inco",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_insurance_currency",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_insurance_value",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_pack_type",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_pack_type_desc",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_po_number",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_release_type",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_service_level",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_total_package_count",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_unit_of_volume",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_unit_of_weight",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_volume_weight",
                table: "ebooking_job_doc_data");

            migrationBuilder.DropColumn(
                name: "doc_volume_weight_unit",
                table: "ebooking_job_doc_data");
        }
    }
}
