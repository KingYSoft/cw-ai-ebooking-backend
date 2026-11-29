using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init258 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "woi_si_net_weight",
                table: "whs_order_item",
                newName: "whs_si_cbm");

            migrationBuilder.RenameColumn(
                name: "woi_si_net_weight",
                table: "ebooking_whs_order_item",
                newName: "whs_si_cbm");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "whs_si_cbm",
                table: "whs_order_item",
                newName: "woi_si_net_weight");

            migrationBuilder.RenameColumn(
                name: "whs_si_cbm",
                table: "ebooking_whs_order_item",
                newName: "woi_si_net_weight");
        }
    }
}
