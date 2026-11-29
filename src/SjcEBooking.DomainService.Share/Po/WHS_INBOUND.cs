using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class WHS_INBOUND : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 入库日期
        /// </summary>
        public DateTime? entry_date { get; set; }
        [MaxLength(200)]
        public string goods_receipt_number { get; set; }
        [MaxLength(200)]
        public string truck_number { get; set; }
        [MaxLength(200)]
        public string factory_name { get; set; }
        [MaxLength(200)]
        public string purchase_order { get; set; }
        [MaxLength(200)]
        public string customs_declaration_number { get; set; }
        [MaxLength(200)]
        public string agent_code { get; set; }

        [Column(TypeName = "ntext")]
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
        /// 状态
        /// </summary>
        [MaxLength(200)]
        public string status { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [MaxLength(200)]
        public string sys_receipt_number { get; set; }
        /// <summary>
        /// 仓库 pk 对应 sys_dept pk
        /// </summary>
        [MaxLength(200)]
        public string warehouse_pk { get; set; }
    }
}
