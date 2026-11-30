using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init33 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "additional_value",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "additional_value_currency",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cargo_value",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cargo_value_currency",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cbm_desc",
                table: "job_doc_data",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "eta",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "etd",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "goods_description",
                table: "job_doc_data",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gross_weight_desc",
                table: "job_doc_data",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "marks_nos",
                table: "job_doc_data",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "no_of_package_desc",
                table: "job_doc_data",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "remarks",
                table: "job_doc_data",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "service_level",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "additional_value",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "additional_value_currency",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "cargo_value",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "cargo_value_currency",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "cbm_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "eta",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "etd",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "goods_description",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "gross_weight_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "marks_nos",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "no_of_package_desc",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "remarks",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "service_level",
                table: "job_doc_data");
        }
    }
}
