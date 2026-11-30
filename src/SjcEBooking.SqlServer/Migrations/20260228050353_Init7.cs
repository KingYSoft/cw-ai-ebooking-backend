using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "job_po",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    shipment_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ref_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    desc = table.Column<string>(type: "ntext", nullable: true),
                    qty = table.Column<int>(type: "int", nullable: true),
                    package = table.Column<int>(type: "int", nullable: true),
                    packtype = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    weight = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    cbm = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    po_head_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User"),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("job_po_pk", x => x.Id);
                },
                comment: "job po");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "job_po");
        }
    }
}
