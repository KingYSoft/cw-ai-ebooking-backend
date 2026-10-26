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
    /// 库存表,当前库存余额表
    /// </summary>
    public class WHS_INVENTORY : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 关联 whs_inbound.pk；库存来自入库单时回写
        /// </summary>
        [MaxLength(200)]
        public string inbound_pk { get; set; }
        /// <summary>
        /// 关联 whs_inbound_item.pk；库存来自入库明细时回写
        /// </summary>
        [MaxLength(200)]
        public string inbound_item_pk { get; set; }
        /// <summary>
        /// Inbound Date / 入库日期；
        /// </summary>
        public DateTime? entry_date { get; set; }
        /// <summary>
        /// Inbound Order No / 入库单号
        /// </summary>
        [MaxLength(200)]
        public string goods_receipt_number { get; set; }
        /// <summary>
        /// Agent Code / 代理代码
        /// </summary>
        [MaxLength(200)]
        public string agent_code { get; set; }
        /// <summary>
        /// Factory Name / 工厂名称
        /// </summary>
        [MaxLength(200)]
        public string factory_name { get; set; }
        /// <summary>
        /// Destination / 目的地
        /// </summary>
        [MaxLength(200)]
        public string destination { get; set; }
        /// <summary>
        /// Cargo Group Code / 货物组别代码
        /// </summary>
        [MaxLength(200)]
        public string commodity { get; set; }
        /// <summary>
        /// Booking No / 订舱号
        /// </summary>
        [MaxLength(200)]
        public string booking_reference { get; set; }
        /// <summary>
        /// PO No / 采购订单号
        /// </summary>
        [MaxLength(200)]
        public string po_number { get; set; }
        /// <summary>
        /// Item Code / 货品编号
        /// </summary>
        [MaxLength(200)]
        public string item_number { get; set; }
        /// <summary>
        /// CTN / 当前库存箱数；
        /// </summary>
        [Precision(18, 5)]
        public decimal? quantity { get; set; }
        /// <summary>
        /// GW / 当前库存毛重
        /// </summary>
        [Precision(18, 5)]
        public decimal? weight { get; set; }
        /// <summary>
        /// GW / 当前库存毛重
        /// </summary>
        [Precision(18, 5)]
        public decimal? cbm { get; set; }
        /// <summary>
        /// Customs Declaration No / 报关单号
        /// </summary>
        [MaxLength(200)]
        public string customs_declaration_number { get; set; }
        /// <summary>
        /// Warehouse Location / 库位；模板中可能多个库位用逗号拼接
        /// </summary>
        [MaxLength(500)]
        public string warehouse_location { get; set; }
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
        /// 
        /// </summary>
        [Precision(18, 5)]
        public decimal? hold_qty { get; set; }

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
        public string whs_order_pk { get; set; }
        [MaxLength(200)]
        public string whs_order_item_pk { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Precision(18, 5)]
        public decimal? package_quantity { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Precision(18, 5)]
        public decimal? hold_package { get; set; }
    }
}
