using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class WHS_ORDER : WHS_ORDER_BASE
    {

        [MaxLength(200)]
        public string wso_ebooking_pk { get; set; }
    }
    public abstract class WHS_ORDER_BASE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 1= cancelled, 0 = not cancelled
        /// </summary>
        public int wso_is_cancelled { get; set; }

        [MaxLength(200)]
        [Comment("transport mode")]
        public string wso_transport_mode { get; set; }

        [MaxLength(200)]
        public string wso_shipment_status { get; set; }

        /// <summary>
        /// save 自动生成 shipment number
        /// </summary>
        [MaxLength(200)]
        public string wso_consign_no { get; set; }

        [MaxLength(200)]
        public string wso_cargo_receipt { get; set; }

        [MaxLength(200)]
        public string wso_house_bill { get; set; }

        [MaxLength(200)]
        public string wso_shipment_type { get; set; }

        [MaxLength(200)]
        public string wso_booking_reference { get; set; }

        [Column(TypeName = "ntext")]
        public string wso_goods_description { get; set; }

        [Column(TypeName = "ntext")]
        public string wso_marks_nos { get; set; }

        [Precision(18, 5)]
        public decimal? wso_goods_value { get; set; }

        [MaxLength(200)]
        public string wso_goods_value_currency { get; set; }

        [Precision(18, 5)]
        public decimal? wso_insurance_value { get; set; }

        [MaxLength(200)]
        public string wso_insurance_currency { get; set; }


        [MaxLength(200)]
        public string wso_release_type { get; set; }


        [MaxLength(200)]
        public string wso_booking_party { get; set; }



        [MaxLength(200)]
        public string wso_etd { get; set; }

        [MaxLength(200)]
        public string wso_eta { get; set; }
        [MaxLength(200)]
        public string wso_cargo_ready { get; set; }
        [MaxLength(200)]
        public string wso_est_pickup { get; set; }
        [MaxLength(200)]
        public string wso_est_delivery { get; set; }

        [MaxLength(200)]
        public string wso_client_requested_eta { get; set; }
        [MaxLength(200)]
        public string wso_freight_terms { get; set; }

        [MaxLength(200)]
        public string wso_service_level { get; set; }

        [MaxLength(200)]
        public string wso_inco { get; set; }

        [MaxLength(200)]
        public string wso_additional_terms { get; set; }

        [MaxLength(200)]
        public string wso_packing_mode { get; set; }

        [Precision(18, 5)]
        public decimal? wso_actual_volume { get; set; }

        [MaxLength(200)]
        public string wso_unit_of_volume { get; set; }

        [Precision(18, 5)]
        public decimal? wso_actual_weight { get; set; }

        [MaxLength(200)]
        public string wso_unit_of_weight { get; set; }
        [Precision(18, 5)]
        public decimal? wso_actual_chargeable { get; set; }
        [MaxLength(200)]
        public string wso_actual_chargeable_unit { get; set; }
        [Precision(18, 5)]
        public decimal? wso_volume_weight { get; set; }
        [MaxLength(200)]
        public string wso_volume_weight_unit { get; set; }

        [MaxLength(200)]
        public string wso_volume_factor { get; set; }

        /// <summary>
        /// total package count
        /// </summary> 
        public int? wso_total_package_count { get; set; }

        public int? wso_outer_packs { get; set; }

        [MaxLength(200)]
        public string wso_pack_type { get; set; }
        [MaxLength(200)]
        public string wso_pack_type_desc { get; set; }

        /// <summary>
        /// CY/CY
        /// </summary>
        [MaxLength(200)]
        public string wso_delivery_mode { get; set; }

        [Column(TypeName = "ntext")]
        public string wso_warehouse_location { get; set; }

        /// <summary>
        /// 1 = split
        /// </summary>
        public int wso_is_split { get; set; }

        [MaxLength(200)]
        public string wso_origin { get; set; }
        [MaxLength(200)]
        public string wso_origin_name { get; set; }

        [MaxLength(200)]
        public string wso_destination { get; set; }
        [MaxLength(200)]
        public string wso_destination_name { get; set; }

        [MaxLength(200)]
        public string wso_place_of_receipt { get; set; }
        [MaxLength(200)]
        public string wso_place_of_receipt_name { get; set; }

        [MaxLength(200)]
        public string wso_place_of_delivery { get; set; }
        [MaxLength(200)]
        public string wso_place_of_delivery_name { get; set; }

        [MaxLength(200)]
        public string wso_load_port { get; set; }
        [MaxLength(200)]
        public string wso_load_port_name { get; set; }

        [MaxLength(200)]
        public string wso_discharge_port { get; set; }
        [MaxLength(200)]
        public string wso_discharge_port_name { get; set; }
        [MaxLength(200)]
        public string wso_supplier_booking { get; set; }

        [MaxLength(200)]
        public string wso_commodity { get; set; }

        [MaxLength(200)]
        public string wso_delivery_due_date { get; set; }

        [MaxLength(200)]
        public string wso_doc_cut_off_date { get; set; }
        [MaxLength(200)]
        public string wso_port_cargo_cut_off_date { get; set; }
        [MaxLength(200)]
        public string wso_so_confirm_date { get; set; }
        [MaxLength(200)]
        public string wso_vgm_cut_off_date { get; set; }
        [MaxLength(200)]
        public string wso_so_number { get; set; }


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
        public string wso_po_number { get; set; }

        /// <summary>
        /// market pk
        /// </summary>
        [MaxLength(200)]
        public string wso_market_pk { get; set; }
        /// <summary>
        /// market code
        /// </summary>
        [MaxLength(200)]
        public string wso_market { get; set; }
        /// <summary>
        /// warehouse pk 与 WHS_WAREHOUSE_DEPT 的 warehouse_pk 查找 数据隔离
        /// </summary>
        [MaxLength(200)]
        public string wso_warehouse_pk { get; set; }

        [MaxLength(200)]
        public string wso_intended_vessel { get; set; }


        [MaxLength(200)]
        public string wso_trade_type { get; set; }

        [MaxLength(200)]
        public string wso_si_cut_off { get; set; }
        [MaxLength(200)]
        public string wso_cfs_cut_off { get; set; }
        [MaxLength(200)]
        public string factory_short_code { get; set; }
        /// <summary>
        /// submit 前 temp number
        /// </summary>
        [MaxLength(200)]
        public string wso_temp_number { get; set; }
        [MaxLength(200)]
        public string wso_customer_so_number { get; set; }
        [MaxLength(200)]
        public string wso_oc_number { get; set; }
        [MaxLength(200)]
        public string wso_customer_code { get; set; }
        [MaxLength(200)]
        public string wso_customer_name { get; set; }

        [MaxLength(1000)]
        public string wso_si_goods_desc { get; set; }

        [MaxLength(200)]
        public string wso_si_vessel_voyage { get; set; }
        public DateTime? wso_si_laden_on_board_date { get; set; }
    }
}