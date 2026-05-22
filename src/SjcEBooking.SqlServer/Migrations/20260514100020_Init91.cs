using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init91 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_routing_routing_parent_pk",
                table: "routing",
                column: "routing_parent_pk");

            migrationBuilder.CreateIndex(
                name: "IX_routing_routing_parent_type",
                table: "routing",
                column: "routing_parent_type");

            migrationBuilder.CreateIndex(
                name: "IX_routing_routing_parent_type_routing_parent_pk",
                table: "routing",
                columns: new[] { "routing_parent_type", "routing_parent_pk" });

            migrationBuilder.CreateIndex(
                name: "IX_pac_job_packing_pac_bkg",
                table: "pac_job_packing",
                column: "pac_bkg");

            migrationBuilder.CreateIndex(
                name: "IX_pac_job_packing_pac_is_active",
                table: "pac_job_packing",
                column: "pac_is_active");

            migrationBuilder.CreateIndex(
                name: "IX_pac_job_packing_pac_shp",
                table: "pac_job_packing",
                column: "pac_shp");

            migrationBuilder.CreateIndex(
                name: "IX_job_po_shipment_pk",
                table: "job_po",
                column: "shipment_pk");

            migrationBuilder.CreateIndex(
                name: "IX_job_notes_parent_table_related_key",
                table: "job_notes",
                columns: new[] { "parent_table", "related_key" });

            migrationBuilder.CreateIndex(
                name: "IX_job_job_job_branch",
                table: "job_job",
                column: "job_branch");

            migrationBuilder.CreateIndex(
                name: "IX_job_job_job_company",
                table: "job_job",
                column: "job_company");

            migrationBuilder.CreateIndex(
                name: "IX_job_job_job_department",
                table: "job_job",
                column: "job_department");

            migrationBuilder.CreateIndex(
                name: "IX_job_job_job_is_active",
                table: "job_job",
                column: "job_is_active");

            migrationBuilder.CreateIndex(
                name: "IX_job_job_job_is_active_job_parent_table_code_job_parent_id_job_branch",
                table: "job_job",
                columns: new[] { "job_is_active", "job_parent_table_code", "job_parent_id", "job_branch" });

            migrationBuilder.CreateIndex(
                name: "IX_job_job_job_parent_table_code_job_parent_id",
                table: "job_job",
                columns: new[] { "job_parent_table_code", "job_parent_id" });

            migrationBuilder.CreateIndex(
                name: "IX_job_doc_data_parent_table_related_key",
                table: "job_doc_data",
                columns: new[] { "parent_table", "related_key" });

            migrationBuilder.CreateIndex(
                name: "IX_ctr_container_ctr_booking",
                table: "ctr_container",
                column: "ctr_booking");

            migrationBuilder.CreateIndex(
                name: "IX_ctr_container_ctr_consol",
                table: "ctr_container",
                column: "ctr_consol");

            migrationBuilder.CreateIndex(
                name: "IX_ctr_container_ctr_is_active",
                table: "ctr_container",
                column: "ctr_is_active");

            migrationBuilder.CreateIndex(
                name: "IX_ctr_container_ctr_shipment",
                table: "ctr_container",
                column: "ctr_shipment");

            migrationBuilder.CreateIndex(
                name: "IX_csl_con_ship_csl_consol",
                table: "csl_con_ship",
                column: "csl_consol");

            migrationBuilder.CreateIndex(
                name: "IX_csl_con_ship_csl_shipment",
                table: "csl_con_ship",
                column: "csl_shipment");

            migrationBuilder.CreateIndex(
                name: "IX_con_consol_con_is_cancelled",
                table: "con_consol",
                column: "con_is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_bkg_booking_bkg_is_cancelled",
                table: "bkg_booking",
                column: "bkg_is_cancelled");

            migrationBuilder.CreateIndex(
                name: "IX_add_job_address_add_address_type",
                table: "add_job_address",
                column: "add_address_type");

            migrationBuilder.CreateIndex(
                name: "IX_add_job_address_add_is_active",
                table: "add_job_address",
                column: "add_is_active");

            migrationBuilder.CreateIndex(
                name: "IX_add_job_address_add_is_active_add_parent_id_add_parent_table_code",
                table: "add_job_address",
                columns: new[] { "add_is_active", "add_parent_id", "add_parent_table_code" });

            migrationBuilder.CreateIndex(
                name: "IX_add_job_address_add_parent_id",
                table: "add_job_address",
                column: "add_parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_add_job_address_add_parent_id_add_parent_table_code",
                table: "add_job_address",
                columns: new[] { "add_parent_id", "add_parent_table_code" });

            migrationBuilder.CreateIndex(
                name: "IX_add_job_address_add_parent_table_code",
                table: "add_job_address",
                column: "add_parent_table_code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_routing_routing_parent_pk",
                table: "routing");

            migrationBuilder.DropIndex(
                name: "IX_routing_routing_parent_type",
                table: "routing");

            migrationBuilder.DropIndex(
                name: "IX_routing_routing_parent_type_routing_parent_pk",
                table: "routing");

            migrationBuilder.DropIndex(
                name: "IX_pac_job_packing_pac_bkg",
                table: "pac_job_packing");

            migrationBuilder.DropIndex(
                name: "IX_pac_job_packing_pac_is_active",
                table: "pac_job_packing");

            migrationBuilder.DropIndex(
                name: "IX_pac_job_packing_pac_shp",
                table: "pac_job_packing");

            migrationBuilder.DropIndex(
                name: "IX_job_po_shipment_pk",
                table: "job_po");

            migrationBuilder.DropIndex(
                name: "IX_job_notes_parent_table_related_key",
                table: "job_notes");

            migrationBuilder.DropIndex(
                name: "IX_job_job_job_branch",
                table: "job_job");

            migrationBuilder.DropIndex(
                name: "IX_job_job_job_company",
                table: "job_job");

            migrationBuilder.DropIndex(
                name: "IX_job_job_job_department",
                table: "job_job");

            migrationBuilder.DropIndex(
                name: "IX_job_job_job_is_active",
                table: "job_job");

            migrationBuilder.DropIndex(
                name: "IX_job_job_job_is_active_job_parent_table_code_job_parent_id_job_branch",
                table: "job_job");

            migrationBuilder.DropIndex(
                name: "IX_job_job_job_parent_table_code_job_parent_id",
                table: "job_job");

            migrationBuilder.DropIndex(
                name: "IX_job_doc_data_parent_table_related_key",
                table: "job_doc_data");

            migrationBuilder.DropIndex(
                name: "IX_ctr_container_ctr_booking",
                table: "ctr_container");

            migrationBuilder.DropIndex(
                name: "IX_ctr_container_ctr_consol",
                table: "ctr_container");

            migrationBuilder.DropIndex(
                name: "IX_ctr_container_ctr_is_active",
                table: "ctr_container");

            migrationBuilder.DropIndex(
                name: "IX_ctr_container_ctr_shipment",
                table: "ctr_container");

            migrationBuilder.DropIndex(
                name: "IX_csl_con_ship_csl_consol",
                table: "csl_con_ship");

            migrationBuilder.DropIndex(
                name: "IX_csl_con_ship_csl_shipment",
                table: "csl_con_ship");

            migrationBuilder.DropIndex(
                name: "IX_con_consol_con_is_cancelled",
                table: "con_consol");

            migrationBuilder.DropIndex(
                name: "IX_bkg_booking_bkg_is_cancelled",
                table: "bkg_booking");

            migrationBuilder.DropIndex(
                name: "IX_add_job_address_add_address_type",
                table: "add_job_address");

            migrationBuilder.DropIndex(
                name: "IX_add_job_address_add_is_active",
                table: "add_job_address");

            migrationBuilder.DropIndex(
                name: "IX_add_job_address_add_is_active_add_parent_id_add_parent_table_code",
                table: "add_job_address");

            migrationBuilder.DropIndex(
                name: "IX_add_job_address_add_parent_id",
                table: "add_job_address");

            migrationBuilder.DropIndex(
                name: "IX_add_job_address_add_parent_id_add_parent_table_code",
                table: "add_job_address");

            migrationBuilder.DropIndex(
                name: "IX_add_job_address_add_parent_table_code",
                table: "add_job_address");
        }
    }
}
