using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class COMMODITY : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }


        [MaxLength(200)]
        public string code { get; set; }
        [MaxLength(1000)]
        public string description { get; set; }

        /// <summary>
        /// Y = forwarding
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = forwarding")]
        public string is_forwarding { get; set; }


        /// <summary>
        /// Y = shipping
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = shipping")]
        public string is_shipping { get; set; }

        /// <summary>
        /// 1 = active
        /// </summary>
        [Comment("1 = active")]
        public int is_active { get; set; }
        /// <summary>
        /// Y = hazardous
        /// </summary>

        [MaxLength(200)]
        [Comment("Y = hazardous")]
        public string is_hazardous { get; set; }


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
