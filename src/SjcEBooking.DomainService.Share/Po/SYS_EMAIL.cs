using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_EMAIL : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(200)]
        public string company_pk { get; set; }

        [MaxLength(200)]
        public string branch_pk { get; set; }

        [MaxLength(200)]
        public string dept_pk { get; set; }

        [MaxLength(200)]
        public string org_code_type { get; set; }

        [MaxLength(200)]
        public string org_code { get; set; }

        [MaxLength(200)]
        public string org_code_name { get; set; }

        [MaxLength(20)]
        public string parent_code { get; set; }

        [MaxLength(200)]
        public string related_key { get; set; }

        [MaxLength(200)]
        public string ref_no { get; set; }

        [MaxLength(50)]
        public string ref_type { get; set; }

        [MaxLength(500)]
        public string subject { get; set; }

        [Column(TypeName = "ntext")]
        public string body_html { get; set; }

        /// <summary>
        /// DRAFT, SCHEDULED, SENDING, SENT, FAILED
        /// </summary>
        [MaxLength(20)]
        public string status { get; set; }

        public DateTime? scheduled_at { get; set; }

        public DateTime? sent_at { get; set; }

        public DateTime? failed_at { get; set; }

        [Column(TypeName = "ntext")]
        public string failure_reason { get; set; }

        public DateTime? last_attempt_at { get; set; }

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
