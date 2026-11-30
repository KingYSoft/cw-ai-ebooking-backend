using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init240 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "pac_e_bkg",
                table: "pac_job_packing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_pac_job_packing_pac_bkg_pac_is_active",
                table: "pac_job_packing",
                columns: new[] { "pac_bkg", "pac_is_active" });

            migrationBuilder.CreateIndex(
                name: "IX_pac_job_packing_pac_e_bkg_pac_is_active",
                table: "pac_job_packing",
                columns: new[] { "pac_e_bkg", "pac_is_active" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_pac_job_packing_pac_bkg_pac_is_active",
                table: "pac_job_packing");

            migrationBuilder.DropIndex(
                name: "IX_pac_job_packing_pac_e_bkg_pac_is_active",
                table: "pac_job_packing");

            migrationBuilder.DropColumn(
                name: "pac_e_bkg",
                table: "pac_job_packing");
        }
    }
}
