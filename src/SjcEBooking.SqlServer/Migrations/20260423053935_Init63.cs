using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init63 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ap_creditor_group",
                table: "org_detail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ar_debtor_group",
                table: "org_detail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "controlling_branch",
                table: "org_detail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "system_company",
                table: "org_detail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "approve_type",
                table: "job_approve",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "1 = reopen, 2 = voidInvoice, 3 = exchangeRate",
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ap_creditor_group",
                table: "org_detail");

            migrationBuilder.DropColumn(
                name: "ar_debtor_group",
                table: "org_detail");

            migrationBuilder.DropColumn(
                name: "controlling_branch",
                table: "org_detail");

            migrationBuilder.DropColumn(
                name: "system_company",
                table: "org_detail");

            migrationBuilder.AlterColumn<int>(
                name: "approve_type",
                table: "job_approve",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0,
                oldComment: "1 = reopen, 2 = voidInvoice, 3 = exchangeRate");
        }
    }
}
