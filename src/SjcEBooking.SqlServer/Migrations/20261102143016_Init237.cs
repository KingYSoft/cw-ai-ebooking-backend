using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init237 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "branch_pk",
                table: "whs_delivery_port");

            migrationBuilder.DropColumn(
                name: "company_pk",
                table: "whs_delivery_port");

            migrationBuilder.RenameColumn(
                name: "dept_pk",
                table: "whs_delivery_port",
                newName: "delivery_dock_pk");

            migrationBuilder.RenameColumn(
                name: "delivery_port_pk",
                table: "whs_delivery_dock",
                newName: "warehouse_pk");

            migrationBuilder.RenameIndex(
                name: "IX_whs_delivery_dock_delivery_port_pk",
                table: "whs_delivery_dock",
                newName: "IX_whs_delivery_dock_warehouse_pk");

            migrationBuilder.AddColumn<string>(
                name: "branch_pk",
                table: "whs_delivery_dock",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_pk",
                table: "whs_delivery_dock",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "dept_pk",
                table: "whs_delivery_dock",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "dock_type",
                table: "whs_delivery_dock",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_port_delivery_dock_pk",
                table: "whs_delivery_port",
                column: "delivery_dock_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_port_delivery_dock_pk_port_code",
                table: "whs_delivery_port",
                columns: new[] { "delivery_dock_pk", "port_code" },
                unique: true,
                filter: "[delivery_dock_pk] IS NOT NULL AND [port_code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_port_warehouse_pk",
                table: "whs_delivery_port",
                column: "warehouse_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_dock_branch_pk",
                table: "whs_delivery_dock",
                column: "branch_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_dock_company_pk",
                table: "whs_delivery_dock",
                column: "company_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_dock_dept_pk",
                table: "whs_delivery_dock",
                column: "dept_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_delivery_dock_warehouse_pk_dock_code",
                table: "whs_delivery_dock",
                columns: new[] { "warehouse_pk", "dock_code" },
                unique: true,
                filter: "[warehouse_pk] IS NOT NULL AND [dock_code] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_whs_delivery_port_delivery_dock_pk",
                table: "whs_delivery_port");

            migrationBuilder.DropIndex(
                name: "IX_whs_delivery_port_delivery_dock_pk_port_code",
                table: "whs_delivery_port");

            migrationBuilder.DropIndex(
                name: "IX_whs_delivery_port_warehouse_pk",
                table: "whs_delivery_port");

            migrationBuilder.DropIndex(
                name: "IX_whs_delivery_dock_branch_pk",
                table: "whs_delivery_dock");

            migrationBuilder.DropIndex(
                name: "IX_whs_delivery_dock_company_pk",
                table: "whs_delivery_dock");

            migrationBuilder.DropIndex(
                name: "IX_whs_delivery_dock_dept_pk",
                table: "whs_delivery_dock");

            migrationBuilder.DropIndex(
                name: "IX_whs_delivery_dock_warehouse_pk_dock_code",
                table: "whs_delivery_dock");

            migrationBuilder.DropColumn(
                name: "branch_pk",
                table: "whs_delivery_dock");

            migrationBuilder.DropColumn(
                name: "company_pk",
                table: "whs_delivery_dock");

            migrationBuilder.DropColumn(
                name: "dept_pk",
                table: "whs_delivery_dock");

            migrationBuilder.DropColumn(
                name: "dock_type",
                table: "whs_delivery_dock");

            migrationBuilder.RenameColumn(
                name: "delivery_dock_pk",
                table: "whs_delivery_port",
                newName: "dept_pk");

            migrationBuilder.RenameColumn(
                name: "warehouse_pk",
                table: "whs_delivery_dock",
                newName: "delivery_port_pk");

            migrationBuilder.RenameIndex(
                name: "IX_whs_delivery_dock_warehouse_pk",
                table: "whs_delivery_dock",
                newName: "IX_whs_delivery_dock_delivery_port_pk");

            migrationBuilder.AddColumn<string>(
                name: "branch_pk",
                table: "whs_delivery_port",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "company_pk",
                table: "whs_delivery_port",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
