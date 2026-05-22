using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init66 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "consignee_code",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "delivery_agent_code",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "np1_code",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "np2_code",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shipper_code",
                table: "job_doc_data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "consignee_code",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "delivery_agent_code",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "np1_code",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "np2_code",
                table: "job_doc_data");

            migrationBuilder.DropColumn(
                name: "shipper_code",
                table: "job_doc_data");
        }
    }
}
