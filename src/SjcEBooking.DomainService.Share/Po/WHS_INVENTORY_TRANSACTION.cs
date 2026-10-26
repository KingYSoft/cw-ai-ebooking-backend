using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// 库存流水表，记录哪些入库、出库、调整单影响了这条库存,
    /// 这条库存从哪里来，被哪个单据使用，数量变化多少，变化前多少，变化后多少
    /// </summary>
    public class WHS_INVENTORY_TRANSACTION : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 库存 PK
        /// </summary>
        [MaxLength(200)]
        public string inventory_pk { get; set; }
        /// <summary>
        /// 库存流水类型INBOUND、OUTBOUND、ADJUST_IN、ADJUST_OUT、LOCK、UNLOCK
        /// </summary>
        [MaxLength(200)]
        public string transaction_type { get; set; }
        /// <summary>
        /// 业务类型：IB、OB、ADJUST、IMPORT 等
        /// </summary>
        [MaxLength(200)]
        public string business_type { get; set; }
        /// <summary>
        /// 关联业务单号，统一记录入库单号、出库单号、调整单号
        /// </summary>
        [MaxLength(200)]
        public string related_order_no { get; set; }
        /// <summary>
        /// 关联业务主表 pk
        /// </summary>
        [MaxLength(200)]
        public string related_order_pk { get; set; }
        /// <summary>
        /// 关联业务明细表 pk
        /// </summary>
        [MaxLength(200)]
        public string related_order_item_pk { get; set; }
        /// <summary>
        /// 来源业务表，例如 whs_inbound_item、whs_outbound_item
        /// </summary>
        [MaxLength(200)]
        public string related_table { get; set; }
        /// <summary>
        /// 入库单号，方便追溯库存来源
        /// </summary>
        [MaxLength(200)]
        public string inbound_order_no { get; set; }
        /// <summary>
        /// 出库单号，方便反查出库使用
        /// </summary>
        [MaxLength(200)]
        public string outbound_order_no { get; set; }
        /// <summary>
        /// PO number
        /// </summary>
        [MaxLength(200)]
        public string po_number { get; set; }
        /// <summary>
        /// Item number 
        /// </summary>
        [MaxLength(200)]
        public string item_number { get; set; }
        /// <summary>
        /// booking number
        /// </summary>
        [MaxLength(200)]
        public string booking_reference { get; set; }
        /// <summary>
        /// 报关号
        /// </summary>
        [MaxLength(200)]
        public string customs_declaration_number { get; set; }
        /// <summary>
        /// 柜号/卡车号
        /// </summary>
        [MaxLength(200)]
        public string truck_number { get; set; }
        /// <summary>
        /// 本次变化数量，入库为正，出库为负
        /// </summary> 
        [Precision(18, 5)]
        public decimal? change_quantity { get; set; }
        /// <summary>
        /// 变化前库存数量
        /// </summary>
        [Precision(18, 5)]
        public decimal? before_quantity { get; set; }
        /// <summary>
        /// 变化后库存数量
        /// </summary>
        [Precision(18, 5)]
        public decimal? after_quantity { get; set; }
        /// <summary>
        /// 本次变化 CBM
        /// </summary>
        [Precision(18, 5)]
        public decimal? change_cbm { get; set; }
        /// <summary>
        /// 变化前 CBM
        /// </summary>
        [Precision(18, 5)]
        public decimal? before_cbm { get; set; }
        /// <summary>
        /// 变化后 CBM
        /// </summary>
        [Precision(18, 5)]
        public decimal? after_cbm { get; set; }
        /// <summary>
        /// 本次变化重量
        /// </summary>
        [Precision(18, 5)]
        public decimal? change_weight { get; set; }
        /// <summary>
        /// 变化前重量
        /// </summary>
        [Precision(18, 5)]
        public decimal? before_weight { get; set; }
        /// <summary>
        /// 变化后重量
        /// </summary>
        [Precision(18, 5)]
        public decimal? after_weight { get; set; }
        /// <summary>
        /// 业务发生日期，入库日期、出库日期或调整日期
        /// </summary>
        public DateTime? transaction_date { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [MaxLength(500)]
        public string remarks { get; set; }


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
        /// market pk
        /// </summary>
        [MaxLength(200)]
        public string whs_market_pk { get; set; }
        /// <summary>
        /// market code
        /// </summary>
        [MaxLength(200)]
        public string whs_market { get; set; }

        [MaxLength(200)]
        public string warehouse_pk { get; set; }

        [MaxLength(200)]
        public string load_plan_pk { get; set; }

        [MaxLength(200)]
        public string load_plan_item_pk { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Precision(18, 5)]
        public decimal? package_quantity { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Precision(18, 5)]
        public decimal? change_package_quantity { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Precision(18, 5)]
        public decimal? before_package_quantity { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Precision(18, 5)]
        public decimal? after_package_quantity { get; set; }
    }
}
