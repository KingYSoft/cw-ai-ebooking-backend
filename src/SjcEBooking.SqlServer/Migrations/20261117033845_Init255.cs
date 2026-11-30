using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init255 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "wso_si_laden_on_board_date",
                table: "whs_order",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_si_vessel_voyage",
                table: "whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "wso_si_laden_on_board_date",
                table: "ebooking_whs_order",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "wso_si_vessel_voyage",
                table: "ebooking_whs_order",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "wso_si_laden_on_board_date",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "wso_si_vessel_voyage",
                table: "whs_order");

            migrationBuilder.DropColumn(
                name: "wso_si_laden_on_board_date",
                table: "ebooking_whs_order");

            migrationBuilder.DropColumn(
                name: "wso_si_vessel_voyage",
                table: "ebooking_whs_order");
        }
    }
}
