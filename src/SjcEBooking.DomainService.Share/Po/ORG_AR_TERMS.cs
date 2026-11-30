using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class ORG_AR_TERMS : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 1: active, 0: inactive
        /// </summary> 
        public int is_active { get; set; }

        [MaxLength(200)]
        public string invoice_class { get; set; }
        [MaxLength(200)]
        public string ar_invoice_term { get; set; }
        [MaxLength(200)]
        public string ar_invoice_days { get; set; }
        [MaxLength(200)]
        public string payment_method { get; set; }

        /// <summary>
        /// related detail pk
        /// </summary>
        [MaxLength(200)]
        public string org_detail { get; set; }
        [MaxLength(200)]
        public string direction { get; set; }

        [MaxLength(200)]
        public string sys_branch { get; set; }
        [MaxLength(200)]
        public string sys_department { get; set; }
        [MaxLength(200)]
        public string job_type { get; set; }
        [MaxLength(200)]
        public string transport_mode { get; set; }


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
