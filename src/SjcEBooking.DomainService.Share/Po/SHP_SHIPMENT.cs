using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SHP_SHIPMENT : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1= cancelled, 0 = not cancelled
        /// </summary>
        public int shp_is_cancelled { get; set; }

        [MaxLength(200)]
        [Comment("transport mode")]
        public string shp_transport_mode { get; set; }

        [MaxLength(200)]
        public string shp_shipment_status { get; set; }

        [MaxLength(200)]
        public string shp_phase { get; set; }

        /// <summary>
        /// save 自动生成 shipment number
        /// </summary>
        [MaxLength(200)]
        public string shp_consign_no { get; set; }

        [MaxLength(200)]
        public string shp_cargo_receipt { get; set; }

        [MaxLength(200)]
        public string shp_consol_reference { get; set; }

        [MaxLength(200)]
        public string shp_house_bill { get; set; }

        [MaxLength(200)]
        public string shp_shipment_type { get; set; }
        /// <summary>
        /// 1= direct booking, 0 = not direct booking
        /// </summary>
        public int shp_is_direct_booking { get; set; }

        /// <summary>
        /// 0 = Booking, 1 = Shipment
        /// </summary>
        public int shp_is_forward_registered { get; set; }

        /// <summary>
        /// shipperRef
        /// </summary>
        [MaxLength(200)]
        public string shp_booking_reference { get; set; }

        [Column(TypeName = "ntext")]
        public string shp_goods_description { get; set; }

        [Column(TypeName = "ntext")]
        public string shp_marks_nos { get; set; }

        [Precision(18, 5)]
        public decimal? shp_goods_value { get; set; }

        [MaxLength(200)]
        public string shp_goods_value_currency { get; set; }

        [Precision(18, 5)]
        public decimal? shp_insurance_value { get; set; }

        [MaxLength(200)]
        public string shp_insurance_currency { get; set; }

        [MaxLength(200)]
        public string shp_packing_order { get; set; }

        [MaxLength(200)]
        public string shp_release_type { get; set; }

        [MaxLength(200)]
        public string shp_export_depot_address { get; set; }

        [MaxLength(200)]
        public string shp_import_depot_address { get; set; }

        [MaxLength(200)]
        public string shp_booking_party { get; set; }

        [MaxLength(200)]
        public string shp_tranship_agent_name { get; set; }

        [MaxLength(200)]
        public string shp_delivery_agent_name { get; set; }

        [MaxLength(200)]
        public string shp_a_rcv { get; set; }

        [MaxLength(200)]
        public string shp_etd { get; set; }

        [MaxLength(200)]
        public string shp_eta { get; set; }
        [MaxLength(200)]
        public string shp_cargo_ready { get; set; }
        [MaxLength(200)]
        public string shp_est_pickup { get; set; }
        [MaxLength(200)]
        public string shp_est_delivery { get; set; }

        [MaxLength(200)]
        public string shp_client_requested_eta { get; set; }
        [MaxLength(200)]
        public string shp_freight_terms { get; set; }

        [MaxLength(200)]
        public string shp_service_level { get; set; }

        [MaxLength(200)]
        public string shp_inco { get; set; }

        [MaxLength(200)]
        public string shp_additional_terms { get; set; }

        [MaxLength(200)]
        public string shp_packing_mode { get; set; }

        [Precision(18, 5)]
        public decimal? shp_actual_volume { get; set; }

        [MaxLength(200)]
        public string shp_unit_of_volume { get; set; }

        [Precision(18, 5)]
        public decimal? shp_actual_weight { get; set; }

        [MaxLength(200)]
        public string shp_unit_of_weight { get; set; }
        [Precision(18, 5)]
        public decimal? shp_actual_chargeable { get; set; }
        [MaxLength(200)]
        public string shp_actual_chargeable_unit { get; set; }
        [Precision(18, 5)]
        public decimal? shp_volume_weight { get; set; }
        [MaxLength(200)]
        public string shp_volume_weight_unit { get; set; }

        [MaxLength(200)]
        public string shp_volume_factor { get; set; }

        /// <summary>
        /// total package count
        /// </summary> 
        public int? shp_total_package_count { get; set; }

        public int? shp_outer_packs { get; set; }

        [MaxLength(200)]
        public string shp_pack_type { get; set; }
        [MaxLength(200)]
        public string shp_pack_type_desc { get; set; }

        [MaxLength(200)]
        public string shp_shipped_on_board { get; set; }

        [MaxLength(200)]
        public string shp_shipped_on_board_date { get; set; }

        /// <summary>
        /// CY/CY
        /// </summary>
        [MaxLength(200)]
        public string shp_delivery_mode { get; set; }

        [MaxLength(200)]
        public string shp_warehouse_location { get; set; }

        [MaxLength(200)]
        public string shp_coload_master_shipment { get; set; }

        [MaxLength(200)]
        public string shp_split_switch_shipment { get; set; }

        /// <summary>
        /// 1= split shipment, 0 = not split shipment
        /// </summary>
        public int shp_is_split_shipment { get; set; }

        [MaxLength(200)]
        public string shp_one_time_quote { get; set; }

        [MaxLength(200)]
        public string shp_origin { get; set; }
        [MaxLength(200)]
        public string shp_origin_name { get; set; }

        [MaxLength(200)]
        public string shp_destination { get; set; }
        [MaxLength(200)]
        public string shp_destination_name { get; set; }

        [MaxLength(200)]
        public string shp_place_of_receipt { get; set; }
        [MaxLength(200)]
        public string shp_place_of_receipt_name { get; set; }

        [MaxLength(200)]
        public string shp_place_of_delivery { get; set; }
        [MaxLength(200)]
        public string shp_place_of_delivery_name { get; set; }

        [MaxLength(200)]
        public string shp_load_port { get; set; }
        [MaxLength(200)]
        public string shp_load_port_name { get; set; }

        [MaxLength(200)]
        public string shp_discharge_port { get; set; }
        [MaxLength(200)]
        public string shp_discharge_port_name { get; set; }

        [MaxLength(200)]
        public string shp_carrier_contract_number { get; set; }
        [MaxLength(200)]
        public string shp_preferred_carrier { get; set; }
        [MaxLength(200)]
        public string shp_preferred_carrier_name { get; set; }

        [MaxLength(200)]
        public string shp_booking_allocation_line { get; set; }

        [MaxLength(200)]
        public string shp_container_load_plan { get; set; }

        [MaxLength(200)]
        public string shp_company_tariff_level { get; set; }

        [MaxLength(200)]
        public string shp_supplier_booking { get; set; }

        [MaxLength(1000)]
        public string shp_commodity { get; set; }

        [MaxLength(200)]
        public string shp_gateway_service_level { get; set; }

        [MaxLength(200)]
        public string shp_delivery_due_date { get; set; }

        public int? shp_transit_time { get; set; }
        [MaxLength(200)]
        public string shp_transit_time_unit { get; set; }

        [MaxLength(200)]
        public string shp_job_rep_sales { get; set; }

        [MaxLength(200)]
        public string shp_job_rep_sales_name { get; set; }

        [MaxLength(200)]
        public string shp_job_rep_ops { get; set; }

        [MaxLength(200)]
        public string shp_job_rep_ops_name { get; set; }

        [MaxLength(200)]
        public string shp_job_rep_cs { get; set; }

        [MaxLength(200)]
        public string shp_job_rep_cs_name { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string shp_bill_of_lading_pdf_url { get; set; }


        [MaxLength(200)]
        public string create_user { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }


        [MaxLength(200)]
        public string shp_so_confirm_date { get; set; }
        [MaxLength(200)]
        public string shp_vgm_cut_off_date { get; set; }
        [MaxLength(200)]
        public string shp_doc_cut_off_date { get; set; }
        [MaxLength(200)]
        public string shp_port_cargo_cut_off_date { get; set; }

        [MaxLength(200)]
        public string shp_gate_in { get; set; }
        [MaxLength(200)]
        public string shp_empty_pickup { get; set; }
        [Precision(18, 5)]
        public decimal? shp_vgm_weight { get; set; }
        [MaxLength(200)]
        public string shp_vgm_weight_unit { get; set; }

        [MaxLength(200)]
        public string shp_so_number { get; set; }
        [MaxLength(200)]
        public string shp_po_number { get; set; }
        [MaxLength(200)]
        public string shp_dagent_fee { get; set; }
        [MaxLength(200)]
        public string shp_ebooking_number { get; set; }
        /// <summary>
        /// cargowise booking number"
        /// </summary>
        [MaxLength(200)]
        [Comment("cargowise booking number")]
        public string shp_agent_system_no { get; set; }
        /// <summary>
        /// carrier service line
        /// </summary>
        [MaxLength(200)]
        [Comment("carrier service line")]
        public string shp_carrier_line { get; set; }

        [MaxLength(200)]
        public string shp_receiving_agent_code { get; set; }
    }
}

