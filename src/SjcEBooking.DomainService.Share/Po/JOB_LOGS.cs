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
    public class JOB_LOGS : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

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

        [MaxLength(200)]
        public string event_code { get; set; }
        [MaxLength(200)]
        public string event_name { get; set; }
        public DateTime? event_time { get; set; }
        public DateTime? posted_time { get; set; }

        [MaxLength(1000)]
        public string reference { get; set; }

        [Column(TypeName = "ntext")]
        public string event_details { get; set; }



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
