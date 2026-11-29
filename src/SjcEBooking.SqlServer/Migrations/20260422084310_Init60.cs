using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init60 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "pac_commodity",
                table: "pac_job_packing",
                type: "ntext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ctr_commodity",
                table: "ctr_container",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ctr_pack_count",
                table: "ctr_container",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ctr_commodity",
                table: "ctr_container");

            migrationBuilder.DropColumn(
                name: "ctr_pack_count",
                table: "ctr_container");

            migrationBuilder.AlterColumn<string>(
                name: "pac_commodity",
                table: "pac_job_packing",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "ntext",
                oldNullable: true);
        }
    }
}
