using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class WHS_OUTBOUND_ITEM : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// PO号
        /// </summary>
        [MaxLength(200)]
        public string po_number { get; set; }
        /// <summary>
        /// Item编码
        /// </summary>
        [MaxLength(200)]
        public string item_number { get; set; }
        /// <summary>
        /// 报关单号
        /// </summary>
        [MaxLength(200)]
        public string customs_declaration_number { get; set; }
        /// <summary>
        /// 柜号/车号
        /// </summary>
        [MaxLength(200)]
        public string truck_number { get; set; }
        /// <summary>
        /// 出库数量
        /// </summary>
        [Precision(18, 5)]
        public decimal? quantity { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        [MaxLength(200)]
        public string uom { get; set; }
        /// <summary>
        /// 重量
        /// </summary>
        [Precision(18, 5)]
        public decimal? weight { get; set; }

        /// <summary>
        /// 体积 CBM
        /// </summary>
        [Precision(18, 5)]
        public decimal? cbm { get; set; }
        /// <summary>
        /// 库存天数/存仓天数
        /// </summary>
        public int? storage_days { get; set; }
        /// <summary>
        /// Booking号
        /// </summary>
        [MaxLength(200)]
        public string booking_reference { get; set; }
        /// <summary>
        /// 目的地
        /// </summary>
        [MaxLength(200)]
        public string destination { get; set; }
        /// <summary>
        /// 货物组别/品类编码
        /// </summary>
        [MaxLength(200)]
        public string commodity { get; set; }
        /// <summary>
        /// 关联入库单号
        /// </summary>
        [MaxLength(200)]
        public string related_inbound_order_no { get; set; }
        /// <summary>
        /// 关联入库日期
        /// </summary> 
        public DateTime? related_inbound_date { get; set; }
        /// <summary>
        /// related pk
        /// </summary>
        [MaxLength(200)]
        public string parent_id { get; set; }
        /// <summary>
        /// related table code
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
        public string inventory_pk { get; set; }

        [MaxLength(200)]
        public string load_plan_item_pk { get; set; }

        [MaxLength(200)]
        public string whs_order_pk { get; set; }
        [MaxLength(200)]
        public string whs_order_item_pk { get; set; }

        [MaxLength(200)]
        public string whs_market_pk { get; set; }
        [MaxLength(200)]
        public string whs_market { get; set; }
        public DateTime? outbound_date { get; set; }
        [MaxLength(200)]
        public string factory_name { get; set; }
        [MaxLength(200)]
        public string container_number { get; set; }

        [Precision(18, 5)]
        public decimal? package_quantity { get; set; }
    }
}
