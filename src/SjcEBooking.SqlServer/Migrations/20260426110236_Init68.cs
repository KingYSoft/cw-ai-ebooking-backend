using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init68 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "pac_chargeable_weight_unit",
                table: "pac_job_packing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "pac_volume_weight_unit",
                table: "pac_job_packing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ctr_chargeable_weight",
                table: "ctr_container",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ctr_chargeable_weight_uom",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ctr_volume_weight",
                table: "ctr_container",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ctr_volume_weight_uom",
                table: "ctr_container",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "pac_chargeable_weight_unit",
                table: "pac_job_packing");

            migrationBuilder.DropColumn(
                name: "pac_volume_weight_unit",
                table: "pac_job_packing");

            migrationBuilder.DropColumn(
                name: "ctr_chargeable_weight",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "ctr_chargeable_weight_uom",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "ctr_volume_weight",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "ctr_volume_weight_uom",
                table: "ctr_container");
        }
    }
}
