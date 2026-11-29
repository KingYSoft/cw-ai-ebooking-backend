using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class JOB_EVENT_TASK : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 1 = active
        /// </summary>
        public int is_active { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [Comment("sort")]
        public int sort { get; set; }

        /// <summary>
        /// related table ,eg. shipment => SHP
        /// </summary>

        [MaxLength(200)]
        public string parent_table { get; set; }
        /// <summary>
        /// related table pk ,eg. shipment.pk
        /// </summary>

        [MaxLength(200)]
        public string related_key { get; set; }

        /// <summary>
        /// event status code
        /// </summary>

        [MaxLength(200)]
        public string event_code { get; set; }
        [MaxLength(500)]
        public string event_desc { get; set; }
        /// <summary>
        /// Clock.Now
        /// </summary>
        public DateTime? event_date { get; set; }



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
