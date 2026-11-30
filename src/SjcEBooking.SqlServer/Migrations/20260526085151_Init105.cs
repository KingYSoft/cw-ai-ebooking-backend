using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init105 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_shp_shipment_list_page",
                table: "shp_shipment",
                columns: new[] { "shp_is_cancelled", "shp_is_forward_registered", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_routing_con_order",
                table: "routing",
                columns: new[] { "routing_parent_type", "routing_parent_pk", "routing_is_active", "routing_leg_order" });

            migrationBuilder.CreateIndex(
                name: "IX_pac_job_packing_shp_container",
                table: "pac_job_packing",
                columns: new[] { "pac_shp", "pac_is_active" })
                .Annotation("SqlServer:Include", new[] { "pac_container_type", "pac_container_count", "pac_container_num" });

            migrationBuilder.CreateIndex(
                name: "IX_job_job_shp_branch_status",
                table: "job_job",
                columns: new[] { "job_parent_table_code", "job_parent_id", "job_branch", "job_is_active" })
                .Annotation("SqlServer:Include", new[] { "job_status", "job_direction", "job_open_date" });

            migrationBuilder.CreateIndex(
                name: "IX_csl_con_ship_shipment_consol",
                table: "csl_con_ship",
                columns: new[] { "csl_shipment", "csl_consol" });

            migrationBuilder.CreateIndex(
                name: "IX_add_job_address_shp_name_filter",
                table: "add_job_address",
                columns: new[] { "add_parent_table_code", "add_address_type", "add_is_active", "add_parent_id" })
                .Annotation("SqlServer:Include", new[] { "add_address_name" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_shp_shipment_list_page",
                table: "shp_shipment");

            migrationBuilder.DropIndex(
                name: "IX_routing_con_order",
                table: "routing");

            migrationBuilder.DropIndex(
                name: "IX_pac_job_packing_shp_container",
                table: "pac_job_packing");

            migrationBuilder.DropIndex(
                name: "IX_job_job_shp_branch_status",
                table: "job_job");

            migrationBuilder.DropIndex(
                name: "IX_csl_con_ship_shipment_consol",
                table: "csl_con_ship");

            migrationBuilder.DropIndex(
                name: "IX_add_job_address_shp_name_filter",
                table: "add_job_address");
        }
    }
}
