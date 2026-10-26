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
    public class ROUTING : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1=active, 0=inactive
        /// </summary>
        [Comment("1=active, 0=inactive")]
        public int routing_is_active { get; set; }

        [MaxLength(200)]
        public string routing_transport_mode { get; set; }
        [MaxLength(200)]
        public int routing_leg_order { get; set; }

        [MaxLength(200)]
        public string routing_transport_type { get; set; }
        [MaxLength(200)]
        public string routing_status { get; set; }
        [MaxLength(200)]
        public string routing_vessel { get; set; }
        [MaxLength(200)]
        public string routing_voyage_flight { get; set; }
        [MaxLength(200)]
        public string routing_load_port { get; set; }
        [MaxLength(200)]
        public string routing_load_port_name { get; set; }
        [MaxLength(200)]
        public string routing_discharge_port { get; set; }
        [MaxLength(200)]
        public string routing_discharge_port_name { get; set; }
        [MaxLength(200)]
        public string routing_etd { get; set; }
        [MaxLength(200)]
        public string routing_atd { get; set; }
        [MaxLength(200)]
        public string routing_eta { get; set; }
        [MaxLength(200)]
        public string routing_ata { get; set; }
        [MaxLength(200)]
        public string routing_carrier { get; set; }
        /// <summary>
        /// eg. SHP, BKG
        /// </summary>
        [Comment("Parent Type")]
        [MaxLength(200)]
        public string routing_parent_type { get; set; }
        /// <summary>
        /// Parent PK, eg. SHP PK, BKG PK
        /// </summary>
        [Comment("Parent PK")]
        [MaxLength(200)]
        public string routing_parent_pk { get; set; }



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
