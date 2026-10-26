using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class VESSEL_LIST : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1 = active
        /// </summary>
        [Comment("1 = active")]
        public int is_active { get; set; }

        [MaxLength(200)]
        public string vessel_name { get; set; }
        [MaxLength(200)]
        public string shipping_provider { get; set; }
        [MaxLength(200)]
        public string lloyds_imo { get; set; }
        [MaxLength(200)]
        public string vessel_type { get; set; }
        [MaxLength(200)]
        public string call_sign { get; set; }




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
