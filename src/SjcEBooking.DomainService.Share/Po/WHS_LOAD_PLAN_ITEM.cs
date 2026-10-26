using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class WHS_LOAD_PLAN_ITEM : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 关联 whs_load_plan.pk
        /// </summary>
        [MaxLength(200)]
        public string load_plan_pk { get; set; }
        /// <summary>
        /// 关联 whs_inventory.inbound_pk
        /// </summary>
        [MaxLength(200)]
        public string inbound_pk { get; set; }
        /// <summary>
        /// 关联 whs_inventory.inbound_item_pk
        /// </summary>
        [MaxLength(200)]
        public string inbound_item_pk { get; set; }
        /// <summary>
        /// 入库日期
        /// </summary>
        public DateTime? entry_date { get; set; }
        /// <summary>
        /// 入库单号
        /// </summary>
        [MaxLength(200)]
        public string goods_receipt_number { get; set; }
        /// <summary>
        /// 代理代码
        /// </summary>
        [MaxLength(200)]
        public string agent_code { get; set; }
        /// <summary>
        /// 工厂名称
        /// </summary>
        [MaxLength(200)]
        public string factory_name { get; set; }
        /// <summary>
        /// Booking Reference
        /// </summary>
        [MaxLength(200)]
        public string booking_reference { get; set; }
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
        /// 目的地
        /// </summary>
        [MaxLength(200)]
        public string destination { get; set; }
        /// <summary>
        /// 货物组别 / Commodity
        /// </summary>
        [MaxLength(200)]
        public string commodity { get; set; }
        /// <summary>
        /// 库位
        /// </summary>
        [MaxLength(200)]
        public string warehouse_location { get; set; }
        /// <summary>
        /// 本次计划出库数量
        /// </summary>
        [Precision(18, 5)]
        public decimal? plan_quantity { get; set; }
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
        /// CBM
        /// </summary>
        [Precision(18, 5)]
        public decimal? cbm { get; set; }
        /// <summary>
        /// 库存天数，根据 outbound_date - entry_date 计算
        /// </summary>
        public int? storage_days { get; set; }
        /// <summary>
        /// 明细备注
        /// </summary>
        [Column(TypeName = "ntext")]
        public string remarks { get; set; }
        /// <summary>
        /// Draft / Confirmed / GeneratedOB / Cancelled
        /// </summary>
        [MaxLength(200)]
        public string status { get; set; }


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
        public string whs_order_pk { get; set; }
        [MaxLength(200)]
        public string whs_order_item_pk { get; set; }
        [MaxLength(200)]
        public string whs_market_pk { get; set; }
        [MaxLength(200)]
        public string whs_market { get; set; }
        [Precision(18, 5)]
        public decimal? carton_quantity { get; set; }
        [MaxLength(200)]
        public string invoice_number { get; set; }
        [MaxLength(200)]
        public string packing_list_number { get; set; }
    }
}
