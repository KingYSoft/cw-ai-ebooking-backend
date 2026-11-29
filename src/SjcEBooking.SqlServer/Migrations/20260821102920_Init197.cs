using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init197 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "sync_status",
                table: "whs_order_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "sync_time",
                table: "whs_order_item",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "is_forward",
                table: "whs_e_docs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "sync_status",
                table: "ebooking_whs_order_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "sync_time",
                table: "ebooking_whs_order_item",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "sync_status",
                table: "whs_order_item");

            migrationBuilder.DropColumn(
                name: "sync_time",
                table: "whs_order_item");

            migrationBuilder.DropColumn(
                name: "is_forward",
                table: "whs_e_docs");

            migrationBuilder.DropColumn(
                name: "sync_status",
                table: "ebooking_whs_order_item");

            migrationBuilder.DropColumn(
                name: "sync_time",
                table: "ebooking_whs_order_item");
        }
    }
}
