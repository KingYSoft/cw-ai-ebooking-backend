using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init114 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "booking_reference",
                table: "whs_inbound");

            migrationBuilder.DropColumn(
                name: "commodity",
                table: "whs_inbound");

            migrationBuilder.DropColumn(
                name: "destination",
                table: "whs_inbound");

            migrationBuilder.AddColumn<string>(
                name: "booking_reference",
                table: "whs_inbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "commodity",
                table: "whs_inbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "destination",
                table: "whs_inbound_item",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "entry_date",
                table: "whs_inbound",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "whs_inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    inbound_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    inbound_item_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    entry_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    goods_receipt_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    agent_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    factory_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    quantity = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    cbm = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    customs_declaration_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    warehouse_location = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_inventory_pk", x => x.Id);
                },
                comment: "whs inventory");

            migrationBuilder.CreateTable(
                name: "whs_inventory_transaction",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    inventory_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transaction_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    business_type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_order_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_order_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_order_item_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    inbound_order_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    outbound_order_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    customs_declaration_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    truck_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    change_quantity = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    before_quantity = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    after_quantity = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    change_cbm = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    before_cbm = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    after_cbm = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    change_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    before_weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    after_weight = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    transaction_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_inventory_transaction_pk", x => x.Id);
                },
                comment: "whs inventory transaction");

            migrationBuilder.CreateTable(
                name: "whs_outbound",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    entry_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    goods_outbound_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    forwarder = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    factory_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_outbound_pk", x => x.Id);
                },
                comment: "whs outbound");

            migrationBuilder.CreateTable(
                name: "whs_outbound_item",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    po_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    item_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    customs_declaration_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    truck_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    quantity = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    uom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    weight = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    storage_days = table.Column<int>(type: "int", nullable: true),
                    booking_reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    commodity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_inbound_order_no = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    related_inbound_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    parent_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    parent_table = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("whs_outbound_item_pk", x => x.Id);
                },
                comment: "whs outbound item");

            migrationBuilder.CreateIndex(
                name: "IX_whs_inventory_pk",
                table: "whs_inventory",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_inventory_transaction_inventory_pk",
                table: "whs_inventory_transaction",
                column: "inventory_pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_inventory_transaction_pk",
                table: "whs_inventory_transaction",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_outbound_pk",
                table: "whs_outbound",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_whs_outbound_item_parent_id_parent_table",
                table: "whs_outbound_item",
                columns: new[] { "parent_id", "parent_table" });

            migrationBuilder.CreateIndex(
                name: "IX_whs_outbound_item_pk",
                table: "whs_outbound_item",
                column: "pk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whs_inventory");

            migrationBuilder.DropTable(
                name: "whs_inventory_transaction");

            migrationBuilder.DropTable(
                name: "whs_outbound");

            migrationBuilder.DropTable(
                name: "whs_outbound_item");

            migrationBuilder.DropColumn(
                name: "booking_reference",
                table: "whs_inbound_item");

            migrationBuilder.DropColumn(
                name: "commodity",
                table: "whs_inbound_item");

            migrationBuilder.DropColumn(
                name: "destination",
                table: "whs_inbound_item");

            migrationBuilder.AlterColumn<string>(
                name: "entry_date",
                table: "whs_inbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "booking_reference",
                table: "whs_inbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "commodity",
                table: "whs_inbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "destination",
                table: "whs_inbound",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
