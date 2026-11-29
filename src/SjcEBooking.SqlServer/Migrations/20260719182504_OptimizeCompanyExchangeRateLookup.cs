using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class OptimizeCompanyExchangeRateLookup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS
(
    SELECT 1
    FROM [dbo].[exchange_rate]
    WHERE [is_active] = 1
      AND
      (
          (NULLIF(LTRIM(RTRIM([exrate_start])), '') IS NOT NULL
           AND TRY_CONVERT(datetime2(0), LTRIM(RTRIM([exrate_start])), 120) IS NULL)
          OR
          (NULLIF(LTRIM(RTRIM([exrate_end])), '') IS NOT NULL
           AND TRY_CONVERT(datetime2(0), LTRIM(RTRIM([exrate_end])), 120) IS NULL)
      )
)
    THROW 51000, 'Active exchange-rate dates must use an ISO-compatible format before applying this migration.', 1;");

            migrationBuilder.AddColumn<DateTime>(
                name: "exrate_end_datetime",
                table: "exchange_rate",
                type: "datetime2(0)",
                nullable: true,
                computedColumnSql: "TRY_CONVERT(datetime2(0), LTRIM(RTRIM([exrate_end])), 120)",
                stored: true);

            migrationBuilder.AddColumn<string>(
                name: "exrate_from_normalized",
                table: "exchange_rate",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                computedColumnSql: "UPPER(LTRIM(RTRIM([exrate_from])))",
                stored: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "exrate_start_datetime",
                table: "exchange_rate",
                type: "datetime2(0)",
                nullable: true,
                computedColumnSql: "TRY_CONVERT(datetime2(0), LTRIM(RTRIM([exrate_start])), 120)",
                stored: true);

            migrationBuilder.AddColumn<string>(
                name: "exrate_to_normalized",
                table: "exchange_rate",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                computedColumnSql: "UPPER(LTRIM(RTRIM([exrate_to])))",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "IX_exchange_rate_lookup_active",
                table: "exchange_rate",
                columns: new[] { "exrate_from_normalized", "exrate_to_normalized", "exrate_start_datetime" },
                filter: "[is_active] = 1")
                .Annotation("SqlServer:Include", new[] { "exrate_end_datetime", "exrate_sell_rate", "exrate_from", "exrate_to" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_exchange_rate_lookup_active",
                table: "exchange_rate");

            migrationBuilder.DropColumn(
                name: "exrate_end_datetime",
                table: "exchange_rate");

            migrationBuilder.DropColumn(
                name: "exrate_from_normalized",
                table: "exchange_rate");

            migrationBuilder.DropColumn(
                name: "exrate_start_datetime",
                table: "exchange_rate");

            migrationBuilder.DropColumn(
                name: "exrate_to_normalized",
                table: "exchange_rate");
        }
    }
}
