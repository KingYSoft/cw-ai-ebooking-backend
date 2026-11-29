
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class JOB_MAWB : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 1 = Active
        /// </summary>
        [Comment("1 = Active")]
        public int is_active { get; set; }

        [MaxLength(200)]
        public string mwb_prefix { get; set; }
        [MaxLength(200)]
        public string mwb_number { get; set; }

        public int mwb_is_borrowed { get; set; }
        [MaxLength(200)]
        public string mwb_borrowed_from { get; set; }
        [MaxLength(200)]
        public string mwb_lend_to { get; set; }
        [MaxLength(200)]
        public string mwb_return_date { get; set; }
        [MaxLength(200)]
        public string mwb_sys_branch { get; set; }
        [MaxLength(200)]
        public string mwb_sys_company { get; set; }

        /// <summary>
        /// related consol pk
        /// </summary>
        [MaxLength(200)]
        public string mwb_con_pk { get; set; }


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
