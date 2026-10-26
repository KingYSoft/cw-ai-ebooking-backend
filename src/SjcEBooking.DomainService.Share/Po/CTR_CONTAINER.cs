using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class CTR_CONTAINER : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// booking pk
        /// </summary>
        [MaxLength(200)]
        public string ctr_booking { get; set; }

        /// <summary>
        /// shipment pk
        /// </summary>
        [MaxLength(200)]
        public string ctr_shipment { get; set; }

        /// <summary>
        /// consol pk
        /// </summary>
        [MaxLength(200)]
        public string ctr_consol { get; set; }


        /// <summary>
        /// 1=active, 0=inactive
        /// </summary> 
        public int ctr_is_active { get; set; }

        /// <summary>
        /// 1=seal ok, 0=seal not ok
        /// </summary>
        public int ctr_is_seal_ok { get; set; }

        /// <summary>
        /// 1=SOC, 0=not SOC
        /// </summary>
        public int ctr_is_soc { get; set; }

        /// <summary>
        /// 1=damaged, 0=not damaged
        /// </summary>
        public int ctr_is_damaged { get; set; }

        [MaxLength(200)]
        public string ctr_container_mode { get; set; }

        [MaxLength(200)]
        public string ctr_container_status { get; set; }

        [MaxLength(200)]
        public string ctr_container_quality { get; set; }

        /// <summary>
        /// 箱数
        /// </summary>
        public int? ctr_count { get; set; }

        /// <summary>
        /// 40GP
        /// </summary>
        [MaxLength(200)]
        public string ctr_type { get; set; }

        [MaxLength(200)]
        public string ctr_container_num { get; set; }

        [MaxLength(200)]
        public string ctr_seal_num { get; set; }



        [Column(TypeName = "ntext")]
        public string ctr_description { get; set; }
        [Column(TypeName = "ntext")]
        public string ctr_commodity { get; set; }
        /// <summary>
        /// 件数
        /// </summary>
        public int? ctr_pack_count { get; set; }

        /// <summary>
        /// CTN
        /// </summary>
        [MaxLength(200)]
        public string ctr_pack_type { get; set; }
        [MaxLength(200)]
        public string ctr_pack_type_desc { get; set; }

        [MaxLength(200)]
        public string ctr_container_storage_location { get; set; }

        [MaxLength(200)]
        public string ctr_purpose { get; set; }

        [MaxLength(200)]
        public string ctr_delivery_mode { get; set; }

        [MaxLength(200)]
        public string ctr_shipping_line { get; set; }

        [MaxLength(200)]
        public string ctr_pack_date { get; set; }

        [MaxLength(200)]
        public string ctr_release_num { get; set; }

        [MaxLength(200)]
        public string ctr_empty_required { get; set; }
        [MaxLength(200)]
        public string ctr_cy_empty_pickup { get; set; }
        [MaxLength(200)]
        public string ctr_cy_empty_return { get; set; }
        [MaxLength(200)]
        public string ctr_fcl_gate_in { get; set; }
        [MaxLength(200)]
        public string ctr_fcl_on_board_vessel { get; set; }

        [MaxLength(200)]
        public string ctr_fcl_unload_from_vessel { get; set; }

        [MaxLength(200)]
        public string ctr_fcl_available { get; set; }

        [MaxLength(200)]
        public string ctr_fcl_gate_out { get; set; }

        [MaxLength(200)]
        public string ctr_arrival_cto_storage_start_date { get; set; }

        [MaxLength(200)]
        public string ctr_empty_returned_by { get; set; }

        [Precision(18, 5)]
        public decimal? ctr_height { get; set; }

        [Precision(18, 5)]
        public decimal? ctr_length { get; set; }

        [Precision(18, 5)]
        public decimal? ctr_width { get; set; }

        [MaxLength(200)]
        public string ctr_total_uom { get; set; }

        [Precision(18, 5)]
        public decimal? ctr_gross_weight { get; set; }

        [MaxLength(200)]
        public string ctr_gross_weight_uom { get; set; }

        [Precision(18, 5)]
        public decimal? ctr_tare_weight { get; set; }

        [Precision(18, 5)]
        public decimal? ctr_volume { get; set; }

        [MaxLength(200)]
        public string ctr_volume_uom { get; set; }

        [Column(TypeName = "ntext")]
        public string ctr_container_notes { get; set; }
        public int? ctr_delivery_sequence { get; set; }

        [MaxLength(200)]
        public string ctr_seal_party { get; set; }

        [MaxLength(200)]
        public string ctr_empty_return_reference { get; set; }



        [MaxLength(200)]
        public string create_user { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }

        /// <summary>
        /// HS Code
        /// </summary>
        [MaxLength(200)]
        public string ctr_harmonised_code { get; set; }

        [Precision(18, 5)]
        public decimal? ctr_volume_weight { get; set; }

        [MaxLength(200)]
        public string ctr_volume_weight_uom { get; set; }

        [Precision(18, 5)]
        public decimal? ctr_chargeable_weight { get; set; }

        [MaxLength(200)]
        public string ctr_chargeable_weight_uom { get; set; }

        [MaxLength(200)]
        public string ctr_empty_pickup { get; set; }
        [MaxLength(200)]
        public string ctr_full_return { get; set; }
        [MaxLength(200)]
        public string ctr_full_pickup { get; set; }
        [MaxLength(200)]
        public string ctr_empty_return { get; set; }
        [MaxLength(200)]
        public string ctr_origin_last_free_date { get; set; }
        [MaxLength(200)]
        public string ctr_dest_last_free_date { get; set; }
    }
}

