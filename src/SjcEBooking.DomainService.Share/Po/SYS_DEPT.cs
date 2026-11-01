using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_DEPT : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        [MaxLength(200)]
        public string code { get; set; }
        [MaxLength(200)]
        public string name { get; set; }
        public int is_active { get; set; }

        [Column(TypeName = "ntext")]
        public string desc { get; set; }

        [MaxLength(200)]
        public string sys_branch { get; set; }
        [MaxLength(200)]
        public string sys_company { get; set; }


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
        /// is warehouse
        /// </summary>
        [Comment("is warehouse")]
        public int is_warehouse { get; set; }
        [Column(TypeName = "ntext")]
        public string logo_base64 { get; set; }
        /// <summary>
        /// 语言
        /// </summary>
        public string language { get; set; }
    }
}

