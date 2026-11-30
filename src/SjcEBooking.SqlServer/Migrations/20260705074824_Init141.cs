using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init141 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "wso_warehouse_pk",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_market_pk",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_warehouse_pk",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "wso_warehouse_pk",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "wso_market_pk",
                table: "ebooking_whs_order");

            migrationBuilder.DropColumn(
                name: "wso_warehouse_pk",
                table: "ebooking_whs_order");
        }
    }
}
