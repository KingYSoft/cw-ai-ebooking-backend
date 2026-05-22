using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init26 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "shp_job_rep_cs",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_job_rep_cs_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_job_rep_ops",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_job_rep_ops_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_job_rep_sales",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shp_job_rep_sales_name",
                table: "shp_shipment",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "shp_job_rep_cs",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_job_rep_cs_name",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_job_rep_ops",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_job_rep_ops_name",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_job_rep_sales",
                table: "shp_shipment");

            migrationBuilder.DropColumn(
                name: "shp_job_rep_sales_name",
                table: "shp_shipment");
        }
    }
}
