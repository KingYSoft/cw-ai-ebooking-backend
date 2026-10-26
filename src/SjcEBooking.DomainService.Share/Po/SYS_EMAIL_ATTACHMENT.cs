using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_EMAIL_ATTACHMENT : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(200)]
        public string email_pk { get; set; }

        [MaxLength(500)]
        public string file_name { get; set; }

        [MaxLength(1000)]
        public string file_path { get; set; }

        public int is_default_file { get; set; }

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
