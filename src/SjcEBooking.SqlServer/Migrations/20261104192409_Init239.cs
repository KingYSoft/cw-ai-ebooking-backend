using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init239 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "wso_customer_code",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_customer_name",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_customer_so_number",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_oc_number",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_customer_code",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_customer_name",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_customer_so_number",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_oc_number",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "wso_customer_code",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "wso_customer_name",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "wso_customer_so_number",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "wso_oc_number",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "wso_customer_code",
                table: "ebooking_whs_order");

            migrationBuilder.DropColumn(
                name: "wso_customer_name",
                table: "ebooking_whs_order");

            migrationBuilder.DropColumn(
                name: "wso_customer_so_number",
                table: "ebooking_whs_order");

            migrationBuilder.DropColumn(
                name: "wso_oc_number",
                table: "ebooking_whs_order");
        }
    }
}
