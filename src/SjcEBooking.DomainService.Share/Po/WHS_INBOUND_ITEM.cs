using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class WHS_INBOUND_ITEM : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(200)]
        public string po_number { get; set; }
        [MaxLength(200)]
        public string item_number { get; set; }
        [MaxLength(200)]
        public string item_desc { get; set; }
        /// <summary>
        /// 体重
        /// </summary>
        [Precision(18, 5)]
        public decimal? weight { get; set; }
        /// <summary>
        /// 件数
        /// </summary>
        [Precision(18, 5)]
        public decimal? quantity { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        [MaxLength(200)]
        public string uom { get; set; }
        /// <summary>
        /// 体积
        /// </summary>
        [Precision(18, 5)]
        public decimal? actual_cbm { get; set; }
        [Precision(18, 5)]
        public decimal? planned_cbm { get; set; }

        [MaxLength(200)]
        public string customs_declaration_number { get; set; }
        [Column(TypeName = "ntext")]
        public string remarks { get; set; }
        /// <summary>
        /// related pk
        /// </summary>
        [MaxLength(200)]
        public string parent_id { get; set; }
        /// <summary>
        /// related table type
        /// </summary>
        [MaxLength(200)]
        public string parent_table { get; set; }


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
        public string destination { get; set; }
        [MaxLength(200)]
        public string commodity { get; set; }
        [MaxLength(200)]
        public string booking_reference { get; set; }
        [MaxLength(200)]
        public string whs_order_pk { get; set; }
        [MaxLength(200)]
        public string whs_order_item_pk { get; set; }

        /// <summary>
        /// 1 = match
        /// </summary>
        public int is_match { get; set; }
        [MaxLength(200)]
        public string whs_market_pk { get; set; }
        [MaxLength(200)]
        public string whs_market { get; set; }
        [Precision(18, 5)]
        public decimal? whs_no_of_pieces { get; set; }

        [MaxLength(200)]
        public string warehouse_pk { get; set; }
    }
}
