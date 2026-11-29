using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "rl_port_code",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    rl_is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    rl_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    rl_port_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    rl_iata = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    rl_has_airport = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    rl_has_seaport = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    rl_has_rail = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    rl_has_terminal = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    rl_country_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("rl_port_code_pk", x => x.Id);
                },
                comment: "port code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "rl_port_code");
        }
    }
}
