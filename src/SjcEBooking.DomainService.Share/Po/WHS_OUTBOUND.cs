using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class WHS_OUTBOUND : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 出库日期 / Outbound Date
        /// </summary>
        public DateTime? entry_date { get; set; }
        /// <summary>
        /// 出库单号 / Outbound Order No；
        /// </summary>
        [MaxLength(200)]
        public string goods_outbound_number { get; set; }
        /// <summary>
        /// 货代/代理/FWD
        /// </summary>
        [MaxLength(200)]
        public string forwarder { get; set; }
        /// <summary>
        /// 工厂名称；
        /// </summary>
        [MaxLength(200)]
        public string factory_name { get; set; }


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
        /// 状态
        /// </summary>
        [MaxLength(200)]
        public string status { get; set; }

        [MaxLength(200)]
        public string load_plan_pk { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [MaxLength(200)]
        public string sys_outbound_number { get; set; }

        [MaxLength(200)]
        public string whs_market_pk { get; set; }
        [MaxLength(200)]
        public string whs_market { get; set; }

        public DateTime? outbound_date { get; set; }
        [MaxLength(200)]
        public string container_number { get; set; }

        [MaxLength(200)]
        public string warehouse_pk { get; set; }
        [MaxLength(200)]
        public string seal_number { get; set; }
        [MaxLength(200)]
        public string container_type { get; set; }
        [Precision(18, 5)]
        public decimal? tare_weight { get; set; }
        [Column(TypeName = "ntext")]
        public string remark { get; set; }

        [MaxLength(200)]
        public string whs_delivery_port_pk { get; set; }
        [MaxLength(200)]
        public string whs_delivery_port { get; set; }
        [MaxLength(200)]
        public string whs_delivery_type { get; set; }
        [MaxLength(200)]
        public string whs_delivery_dock { get; set; }
        [MaxLength(200)]
        public string whs_vessel { get; set; }
        [MaxLength(200)]
        public string whs_voyage { get; set; }
        [MaxLength(200)]
        public DateTime? whs_laden_on_board_date { get; set; }
    }
}