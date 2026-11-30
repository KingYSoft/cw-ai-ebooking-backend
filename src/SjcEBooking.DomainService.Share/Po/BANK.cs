using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class BANK : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }


        [MaxLength(200)]
        public string code { get; set; }
        [MaxLength(1000)]
        public string description { get; set; }
        [MaxLength(200)]
        public string bank_name { get; set; }
        [MaxLength(200)]
        public string account_num { get; set; }
        [MaxLength(200)]
        public string currency { get; set; }
        [MaxLength(200)]
        public string account_type { get; set; }
        [MaxLength(200)]
        public string bank_abbreviation { get; set; }
        [MaxLength(200)]
        public string account_eft { get; set; }
        [MaxLength(200)]
        public string gl_account { get; set; }
        [MaxLength(1000)]
        public string bank_address { get; set; }
        [MaxLength(200)]
        public string branch { get; set; }
        [MaxLength(200)]
        public string company { get; set; }
        /// <summary>
        /// 1 = active
        /// </summary> 
        [Comment("1 = active")]
        public int is_active { get; set; }
        [MaxLength(200)]
        public string swift { get; set; }

        [MaxLength(200)]
        public string cn_name { get; set; }
        [MaxLength(200)]
        public string cn_address { get; set; }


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
