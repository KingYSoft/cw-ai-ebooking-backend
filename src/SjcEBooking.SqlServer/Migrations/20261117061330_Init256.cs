using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init256 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "woi_si_gross_weight",
                table: "whs_order_item",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "woi_si_net_weight",
                table: "whs_order_item",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "woi_si_gross_weight",
                table: "ebooking_whs_order_item",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "woi_si_net_weight",
                table: "ebooking_whs_order_item",
                type: "decimal(18,5)",
                precision: 18,
                scale: 5,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "woi_si_gross_weight",
                table: "whs_order_item");

            migrationBuilder.DropColumn(
                name: "woi_si_net_weight",
                table: "whs_order_item");

            migrationBuilder.DropColumn(
                name: "woi_si_gross_weight",
                table: "ebooking_whs_order_item");

            migrationBuilder.DropColumn(
                name: "woi_si_net_weight",
                table: "ebooking_whs_order_item");
        }
    }
}
