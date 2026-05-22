using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_currency_IsDeleted",
                table: "currency");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "currency");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "currency");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "currency");

            migrationBuilder.AddColumn<string>(
                name: "ttl_temp_number",
                table: "ttl_temp_lines",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "临时账单号");

            migrationBuilder.AlterColumn<decimal>(
                name: "jch_ts_sell_amt",
                table: "jch_job_charge",
                type: "decimal(18,10)",
                precision: 18,
                scale: 10,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "jch_is_locked",
                table: "jch_job_charge",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "bkg_job_rep_cs",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_job_rep_cs_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_job_rep_ops",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_job_rep_ops_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_job_rep_sales",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkg_job_rep_sales_name",
                table: "bkg_booking",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ttl_temp_number",
                table: "ttl_temp_lines");

            migrationBuilder.DropColumn(
                name: "jch_is_locked",
                table: "jch_job_charge");

            migrationBuilder.DropColumn(
                name: "bkg_job_rep_cs",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_job_rep_cs_name",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_job_rep_ops",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_job_rep_ops_name",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_job_rep_sales",
                table: "bkg_booking");

            migrationBuilder.DropColumn(
                name: "bkg_job_rep_sales_name",
                table: "bkg_booking");

            migrationBuilder.AlterColumn<int>(
                name: "jch_ts_sell_amt",
                table: "jch_job_charge",
                type: "int",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,10)",
                oldPrecision: 18,
                oldScale: 10,
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "currency",
                type: "bigint",
                nullable: true,
                comment: "Deleter User");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "currency",
                type: "datetime2",
                nullable: true,
                comment: "Deletion Time");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "currency",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "1=Deleted");

            migrationBuilder.CreateIndex(
                name: "IX_currency_IsDeleted",
                table: "currency",
                column: "IsDeleted");
        }
    }
}
