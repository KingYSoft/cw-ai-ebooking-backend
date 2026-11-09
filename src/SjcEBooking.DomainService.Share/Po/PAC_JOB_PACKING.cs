using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class PAC_JOB_PACKING : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1=active, 0=inactive
        /// </summary> 
        public int pac_is_active { get; set; }
        /// <summary>
        /// number of packages in the packing, e.g. 10 cartons, 5 pallets
        /// </summary> 
        public int? pac_package_count { get; set; }

        /// <summary>
        /// PLT, PKG, CTN
        /// </summary>
        [MaxLength(200)]
        public string pac_pack_type { get; set; }
        [MaxLength(200)]
        public string pac_pack_type_desc { get; set; }
        /// <summary>
        /// 1,2,3... sequence of the packing for the job
        /// </summary>
        public int? pac_container_packing_order { get; set; }

        [Precision(18, 5)]
        public decimal? pac_gross_weight { get; set; }
        [MaxLength(200)]
        public string pac_weight_unit { get; set; }

        [Precision(18, 5)]
        public decimal? pac_chargeable_weight { get; set; }
        [MaxLength(200)]
        public string pac_chargeable_weight_unit { get; set; }

        [Precision(18, 5)]
        public decimal? pac_volume_weight { get; set; }
        [MaxLength(200)]
        public string pac_volume_weight_unit { get; set; }

        [Precision(18, 5)]
        public decimal? pac_length { get; set; }
        [Precision(18, 5)]
        public decimal? pac_height { get; set; }
        [Precision(18, 5)]
        public decimal? pac_width { get; set; }

        [MaxLength(200)]
        public string pac_uom { get; set; }

        [Precision(18, 5)]
        public decimal? pac_actual_volume { get; set; }
        [MaxLength(200)]
        public string pac_actual_volume_uom { get; set; }

        [Column(TypeName = "ntext")]
        public string pac_description { get; set; }

        /// <summary>
        /// HS Code
        /// </summary>
        [MaxLength(200)]
        public string pac_harmonised_code { get; set; }
        /// <summary>
        /// GEN, DGR, OOG, REEFER
        /// </summary>
        [Column(TypeName = "ntext")]
        public string pac_commodity { get; set; }

        [Column(TypeName = "ntext")]
        public string pac_marks_and_numbers { get; set; }
        /// <summary>
        /// shipment pk, for the packing which is directly linked to shipment, not through job
        /// </summary>
        [MaxLength(200)]
        public string pac_shp { get; set; }

        /// <summary>
        /// related booking pk
        /// </summary>
        [MaxLength(200)]
        public string pac_bkg { get; set; }

        /// <summary>
        /// related eBooking booking pk
        /// </summary>
        [MaxLength(200)]
        public string pac_e_bkg { get; set; }

        [MaxLength(200)]
        public string pac_ref_number { get; set; }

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
        /// 箱数
        /// </summary>
        public int? pac_container_count { get; set; }
        /// <summary>
        /// 40GP
        /// </summary>
        [MaxLength(200)]
        public string pac_container_type { get; set; }

        [MaxLength(200)]
        public string pac_container_num { get; set; }

        [MaxLength(200)]
        public string pac_seal_num { get; set; }

        /// <summary>
        /// 1=SOC, 0=not SOC
        /// </summary>
        public int pac_is_soc { get; set; }

        [MaxLength(500)]
        public string pac_remark { get; set; }
    }
}
