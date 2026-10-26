

using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    ///  relate
    /// </summary>
    public class DIC_CHARGE_CODE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(200)]
        public string code { get; set; }

        [MaxLength(1000)]
        public string description { get; set; }

        [MaxLength(1000)]
        public string language_description { get; set; }
        /// <summary>
        /// 1 = active
        /// </summary>
        [Comment("1 = active")]
        public int is_active { get; set; }
        [MaxLength(200)]
        public string type { get; set; }
        [MaxLength(200)]
        public string margin { get; set; }
        [MaxLength(200)]
        public string tax { get; set; }
        [MaxLength(200)]
        public string with_hoilding { get; set; }
        [MaxLength(200)]
        public string calculator { get; set; }
        public int print_sequence { get; set; }

        [MaxLength(200)]
        public string system_company { get; set; }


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
        public string revenue_account { get; set; }
        [MaxLength(200)]
        public string wip_account { get; set; }
        [MaxLength(200)]
        public string cost_account { get; set; }
        [MaxLength(200)]
        public string accural_account { get; set; }
        [MaxLength(200)]
        public string charge_group { get; set; }
        [MaxLength(200)]
        public string charge_other_group { get; set; }
        [MaxLength(1000)]
        public string cn_desc { get; set; }
        [MaxLength(1000)]
        public string vn_desc { get; set; }
    }
}
