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
    /// 市场表
    /// </summary>
    public class WHS_MARKET : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 1 = active
        /// </summary> 
        public int is_active { get; set; }

        /// <summary>
        /// 市场代码 / Market
        /// </summary>
        [MaxLength(200)]
        public string market { get; set; }
        /// <summary>
        /// Plant ID / 工厂或市场对应代码
        /// </summary>
        [MaxLength(200)]
        public string plant_id { get; set; }
        /// <summary>
        /// 运输方式，例如 Air / Ocean
        /// </summary>
        [MaxLength(200)]
        public string shipping_mode { get; set; }
        [MaxLength(200)]
        public string port_code { get; set; }
        /// <summary>
        /// 卸货港 / 目的港
        /// </summary>
        [MaxLength(200)]
        public string port_of_discharge { get; set; }

        /// <summary>
        /// 最终目的地 / Destination
        /// </summary>
        [MaxLength(200)]
        public string destination { get; set; }
        /// <summary>
        /// 备注
        /// </summary>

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
    }
}
