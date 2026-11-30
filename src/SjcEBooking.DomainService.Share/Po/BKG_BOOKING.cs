using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class BKG_BOOKING : BKG_BOOKING_BASE
    {
        /// <summary>
        /// ebooking number 的唯一编号 对应 ebooking_BKG_BOOKING 表中的 bkg_consign_no
        /// </summary>
        [MaxLength(200)]
        public string bkg_ebooking_number { get; set; }
        /// <summary>
        /// 1 = from ebooking
        /// 0 = from booking
        /// </summary>
        public int bkg_is_ebooking { get; set; }

        /// <summary>
        /// ebooking 需要 vessel
        /// </summary>
        [MaxLength(200)]
        public string bkg_vessel { get; set; }
        /// <summary>
        /// ebooking 需要 voyage
        /// </summary>
        [MaxLength(200)]
        public string bkg_voyage { get; set; }
    }
    public abstract class BKG_BOOKING_BASE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1= cancelled, 0 = not cancelled
        /// </summary>
        public int bkg_is_cancelled { get; set; }

        [MaxLength(200)]
        [Comment("transport mode")]
        public string bkg_transport_mode { get; set; }

        /// <summary>
        /// shipment status
        /// </summary>
        [MaxLength(200)]
        public string bkg_shipment_status { get; set; }

        [MaxLength(200)]
        public string bkg_phase { get; set; }

        /// <summary>
        /// save 自动生成 booking number
        /// </summary>
        [MaxLength(200)]
        public string bkg_consign_no { get; set; }

        [MaxLength(200)]
        public string bkg_cargo_receipt { get; set; }

        [MaxLength(200)]
        public string bkg_consol_reference { get; set; }

        [MaxLength(200)]
        public string bkg_house_bill { get; set; }

        [MaxLength(200)]
        public string bkg_shipment_type { get; set; }
        ///// <summary>
        ///// 1= direct booking, 0 = not direct booking
        ///// </summary>
        // public int bkg_is_direct_booking { get; set; }

        /// <summary>
        /// 0 = Booking, 1 = Shipment
        /// 为 1 则表示 已经转为 shipment
        /// </summary>
        public int bkg_is_forward_registered { get; set; }

        [MaxLength(200)]
        public string bkg_booking_reference { get; set; }

        [Column(TypeName = "ntext")]
        public string bkg_goods_description { get; set; }

        [Column(TypeName = "ntext")]
        public string bkg_marks_nos { get; set; }

        [Precision(18, 5)]
        public decimal? bkg_goods_value { get; set; }

        [MaxLength(200)]
        public string bkg_goods_value_currency { get; set; }

        [Precision(18, 5)]
        public decimal? bkg_insurance_value { get; set; }

        [MaxLength(200)]
        public string bkg_insurance_currency { get; set; }

        [MaxLength(200)]
        public string bkg_packing_order { get; set; }

        [MaxLength(200)]
        public string bkg_release_type { get; set; }

        [MaxLength(200)]
        public string bkg_export_depot_address { get; set; }

        [MaxLength(200)]
        public string bkg_import_depot_address { get; set; }

        [MaxLength(200)]
        public string bkg_booking_party { get; set; }

        [MaxLength(200)]
        public string bkg_tranship_agent_name { get; set; }

        [MaxLength(200)]
        public string bkg_delivery_agent_name { get; set; }

        [MaxLength(200)]
        public string bkg_a_rcv { get; set; }

        [MaxLength(200)]
        public string bkg_etd { get; set; }

        [MaxLength(200)]
        public string bkg_eta { get; set; }
        [MaxLength(200)]
        public string bkg_cargo_ready { get; set; }
        [MaxLength(200)]
        public string bkg_est_pickup { get; set; }
        [MaxLength(200)]
        public string bkg_est_delivery { get; set; }

        [MaxLength(200)]
        public string bkg_client_requested_eta { get; set; }
        [MaxLength(200)]
        public string bkg_freight_terms { get; set; }

        [MaxLength(200)]
        public string bkg_service_level { get; set; }

        [MaxLength(200)]
        public string bkg_inco { get; set; }

        [MaxLength(200)]
        public string bkg_additional_terms { get; set; }

        [MaxLength(200)]
        public string bkg_packing_mode { get; set; }

        [Precision(18, 5)]
        public decimal? bkg_actual_volume { get; set; }

        [MaxLength(200)]
        public string bkg_unit_of_volume { get; set; }

        [Precision(18, 5)]
        public decimal? bkg_actual_weight { get; set; }

        [MaxLength(200)]
        public string bkg_unit_of_weight { get; set; }
        [Precision(18, 5)]
        public decimal? bkg_actual_chargeable { get; set; }
        [MaxLength(200)]
        public string bkg_actual_chargeable_unit { get; set; }
        [Precision(18, 5)]
        public decimal? bkg_volume_weight { get; set; }
        [MaxLength(200)]
        public string bkg_volume_weight_unit { get; set; }

        [MaxLength(200)]
        public string bkg_volume_factor { get; set; }

        /// <summary>
        /// total package count
        /// </summary>
        public int? bkg_total_package_count { get; set; }

        public int? bkg_outer_packs { get; set; }

        [MaxLength(200)]
        public string bkg_pack_type { get; set; }
        [MaxLength(200)]
        public string bkg_pack_type_desc { get; set; }

        [MaxLength(200)]
        public string bkg_shipped_on_board { get; set; }

        [MaxLength(200)]
        public string bkg_shipped_on_board_date { get; set; }

        /// <summary>
        /// CY/CY
        /// </summary>
        [MaxLength(200)]
        public string bkg_delivery_mode { get; set; }

        [MaxLength(200)]
        public string bkg_warehouse_location { get; set; }

        [MaxLength(200)]
        public string bkg_coload_master_shipment { get; set; }

        [MaxLength(200)]
        public string bkg_split_switch_shipment { get; set; }

        /// <summary>
        /// 1= split shipment, 0 = not split shipment
        /// </summary>
        public int bkg_is_split_shipment { get; set; }

        [MaxLength(200)]
        public string bkg_one_time_quote { get; set; }

        [MaxLength(200)]
        public string bkg_origin { get; set; }
        [MaxLength(200)]
        public string bkg_origin_name { get; set; }

        [MaxLength(200)]
        public string bkg_destination { get; set; }
        [MaxLength(200)]
        public string bkg_destination_name { get; set; }

        [MaxLength(200)]
        public string bkg_place_of_receipt { get; set; }
        [MaxLength(200)]
        public string bkg_place_of_receipt_name { get; set; }

        [MaxLength(200)]
        public string bkg_place_of_delivery { get; set; }
        [MaxLength(200)]
        public string bkg_place_of_delivery_name { get; set; }

        [MaxLength(200)]
        public string bkg_load_port { get; set; }
        [MaxLength(200)]
        public string bkg_load_port_name { get; set; }

        [MaxLength(200)]
        public string bkg_discharge_port { get; set; }
        [MaxLength(200)]
        public string bkg_discharge_port_name { get; set; }

        [MaxLength(200)]
        public string bkg_carrier_contract_number { get; set; }
        [MaxLength(200)]
        public string bkg_preferred_carrier { get; set; }
        [MaxLength(200)]
        public string bkg_preferred_carrier_name { get; set; }

        [MaxLength(200)]
        public string bkg_booking_allocation_line { get; set; }

        [MaxLength(200)]
        public string bkg_container_load_plan { get; set; }

        [MaxLength(200)]
        public string bkg_company_tariff_level { get; set; }

        [MaxLength(200)]
        public string bkg_supplier_booking { get; set; }

        [MaxLength(1000)]
        public string bkg_commodity { get; set; }

        [MaxLength(200)]
        public string bkg_gateway_service_level { get; set; }

        [MaxLength(200)]
        public string bkg_delivery_due_date { get; set; }

        public int? bkg_transit_time { get; set; }
        [MaxLength(200)]
        public string bkg_transit_time_unit { get; set; }

        [MaxLength(200)]
        public string bkg_job_rep_sales { get; set; }

        [MaxLength(200)]
        public string bkg_job_rep_sales_name { get; set; }

        [MaxLength(200)]
        public string bkg_job_rep_ops { get; set; }

        [MaxLength(200)]
        public string bkg_job_rep_ops_name { get; set; }

        [MaxLength(200)]
        public string bkg_job_rep_cs { get; set; }

        [MaxLength(200)]
        public string bkg_job_rep_cs_name { get; set; }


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
        public string bkg_so_confirm_date { get; set; }
        [MaxLength(200)]
        public string bkg_vgm_cut_off_date { get; set; }
        [MaxLength(200)]
        public string bkg_doc_cut_off_date { get; set; }
        [MaxLength(200)]
        public string bkg_port_cargo_cut_off_date { get; set; }
        [MaxLength(200)]
        public string bkg_so_number { get; set; }
        [MaxLength(200)]
        public string bkg_po_number { get; set; }

        [MaxLength(200)]
        public string bkg_dagent_fee { get; set; }

        /// <summary>
        /// booking status
        /// Draft / Saved / Submitted / Request for Approve / Approved / Booking Released / SI Submitted / ....
        /// </summary>
        [MaxLength(200)]
        public string bkg_status { get; set; }
        /// <summary>
        /// 1 = allow bcn
        /// </summary>
        public int bkg_allow_bcn { get; set; }

        /// <summary>
        /// Cargowise booking number
        /// </summary>
        [MaxLength(200)]
        [Comment("cargowise booking number")]
        public string bkg_agent_system_no { get; set; }
        [MaxLength(200)]
        public string bkg_receiving_agent_code { get; set; }

    }
}

