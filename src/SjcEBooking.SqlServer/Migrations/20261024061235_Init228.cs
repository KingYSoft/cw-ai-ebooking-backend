using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init228 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ctr_dest_last_free_date",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ctr_empty_pickup",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ctr_empty_return",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ctr_full_pickup",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ctr_full_return",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ctr_origin_last_free_date",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ctr_dest_last_free_date",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "ctr_empty_pickup",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "ctr_empty_return",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "ctr_full_pickup",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "ctr_full_return",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "ctr_origin_last_free_date",
                table: "ctr_container");
        }
    }
}
