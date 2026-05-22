using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init23 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "airlines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "Y", comment: "Y = active"),
                    three_char = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    two_character_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    numeric_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    airline_name1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    airline_name2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address_line1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    address_line2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    airline_city = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    airline_state = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    postcode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    airline_country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    cass_controlled = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("airlines_pk", x => x.Id);
                },
                comment: "airlines");

            migrationBuilder.CreateTable(
                name: "bank",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    bank_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    account_num = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    account_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bank_abbreviation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    account_eft = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    gl_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bank_address = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "Y", comment: "Y = active"),
                    swift = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("bank_pk", x => x.Id);
                },
                comment: "bank");

            migrationBuilder.CreateTable(
                name: "commodity",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    is_forwarding = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = forwarding"),
                    is_shipping = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = shipping"),
                    is_active = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "Y", comment: "Y = active"),
                    is_hazardous = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = hazardous"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("commodity_pk", x => x.Id);
                },
                comment: "commodities");

            migrationBuilder.CreateTable(
                name: "container_type",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "Y", comment: "Y = active"),
                    code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    container_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    iata_class = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    teu = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true, defaultValue: 0m),
                    height = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true, defaultValue: 0m),
                    length = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true, defaultValue: 0m),
                    width = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true, defaultValue: 0m),
                    gross_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true, defaultValue: 0m),
                    tare_weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true, defaultValue: 0m),
                    capacity_m3 = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true, defaultValue: 0m),
                    iso = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = ISO"),
                    iso_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    iso_size = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    iso_description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("container_type_pk", x => x.Id);
                },
                comment: "container type");

            migrationBuilder.CreateTable(
                name: "shipping_lines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "Y", comment: "Y = active"),
                    carrier_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    scac_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_nvo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = NVO"),
                    ocean_carrier_messaging = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = Ocean Carrier Messaging"),
                    global_sailing_schedule = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = Global Sailing Schedule"),
                    container_automation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = Container Automation"),
                    e_si = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = eSI"),
                    e_vgm = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = eVGM"),
                    e_so = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = eSO"),
                    e_manifest = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "N", comment: "Y = eManifest"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("shipping_lines_pk", x => x.Id);
                },
                comment: "shipping lines");

            migrationBuilder.CreateTable(
                name: "vessel_list",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    is_active = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, defaultValue: "Y", comment: "Y = active"),
                    vessel_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    shipping_provider = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    lloyds_imo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    vessel_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    call_sign = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("vessel_list_pk", x => x.Id);
                },
                comment: "vessel");

            migrationBuilder.CreateIndex(
                name: "IX_airlines_pk",
                table: "airlines",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_bank_pk",
                table: "bank",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_commodity_pk",
                table: "commodity",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_container_type_pk",
                table: "container_type",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_shipping_lines_pk",
                table: "shipping_lines",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_vessel_list_pk",
                table: "vessel_list",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "airlines");

            migrationBuilder.DropTable(
                name: "bank");

            migrationBuilder.DropTable(
                name: "commodity");

            migrationBuilder.DropTable(
                name: "container_type");

            migrationBuilder.DropTable(
                name: "shipping_lines");

            migrationBuilder.DropTable(
                name: "vessel_list");
        }
    }
}
