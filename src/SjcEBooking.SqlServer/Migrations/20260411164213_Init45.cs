using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init45 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "add_port_code",
                table: "add_job_address",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "log_entity_change_set",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BrowserInfo = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    ClientIpAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    ClientName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExtensionData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpersonatorTenantId = table.Column<int>(type: "int", nullable: true),
                    ImpersonatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    TenantId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_log_entity_change_set", x => x.Id);
                },
                comment: "entity change set");

            migrationBuilder.CreateTable(
                name: "log_entity_change",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChangeTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangeType = table.Column<byte>(type: "tinyint", nullable: false),
                    EntityChangeSetId = table.Column<long>(type: "bigint", nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(48)", maxLength: 48, nullable: true),
                    EntityTypeFullName = table.Column<string>(type: "nvarchar(192)", maxLength: 192, nullable: true),
                    TenantId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_log_entity_change", x => x.Id);
                    table.ForeignKey(
                        name: "FK_log_entity_change_log_entity_change_set_EntityChangeSetId",
                        column: x => x.EntityChangeSetId,
                        principalTable: "log_entity_change_set",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "entity change");

            migrationBuilder.CreateTable(
                name: "log_entity_property_change",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityChangeId = table.Column<long>(type: "bigint", nullable: false),
                    NewValue = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    OriginalValue = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    PropertyName = table.Column<string>(type: "nvarchar(96)", maxLength: 96, nullable: true),
                    PropertyTypeFullName = table.Column<string>(type: "nvarchar(192)", maxLength: 192, nullable: true),
                    TenantId = table.Column<int>(type: "int", nullable: true),
                    NewValueHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OriginalValueHash = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_log_entity_property_change", x => x.Id);
                    table.ForeignKey(
                        name: "FK_log_entity_property_change_log_entity_change_EntityChangeId",
                        column: x => x.EntityChangeId,
                        principalTable: "log_entity_change",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "entity property change");

            migrationBuilder.CreateIndex(
                name: "IX_log_entity_change_EntityChangeSetId",
                table: "log_entity_change",
                column: "EntityChangeSetId");

            migrationBuilder.CreateIndex(
                name: "IX_log_entity_change_EntityTypeFullName_EntityId",
                table: "log_entity_change",
                columns: new[] { "EntityTypeFullName", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_log_entity_change_set_TenantId_CreationTime",
                table: "log_entity_change_set",
                columns: new[] { "TenantId", "CreationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_log_entity_change_set_TenantId_Reason",
                table: "log_entity_change_set",
                columns: new[] { "TenantId", "Reason" });

            migrationBuilder.CreateIndex(
                name: "IX_log_entity_change_set_TenantId_UserId",
                table: "log_entity_change_set",
                columns: new[] { "TenantId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_log_entity_property_change_EntityChangeId",
                table: "log_entity_property_change",
                column: "EntityChangeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "log_entity_property_change");

            migrationBuilder.DropTable(
                name: "log_entity_change");

            migrationBuilder.DropTable(
                name: "log_entity_change_set");

            migrationBuilder.DropColumn(
                name: "add_port_code",
                table: "add_job_address");
        }
    }
}
