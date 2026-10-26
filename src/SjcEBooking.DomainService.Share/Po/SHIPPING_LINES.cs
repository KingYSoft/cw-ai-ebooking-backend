using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SHIPPING_LINES : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1 = active
        /// </summary>
        [MaxLength(200)]
        [Comment("1 = active")]
        public int is_active { get; set; }


        [MaxLength(200)]
        public string carrier_name { get; set; }
        [MaxLength(200)]
        public string scac_code { get; set; }
        /// <summary>
        /// Y = nvo
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = NVO")]
        public string is_nvo { get; set; }
        /// <summary>
        /// Y = Ocean Carrier Messaging
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = Ocean Carrier Messaging")]
        public string ocean_carrier_messaging { get; set; }
        /// <summary>
        /// Y = Global Sailing Schedule
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = Global Sailing Schedule")]
        public string global_sailing_schedule { get; set; }
        /// <summary>
        /// Y = Container Automation
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = Container Automation")]
        public string container_automation { get; set; }
        /// <summary>
        /// Y = eSI
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = eSI")]
        public string e_si { get; set; }
        /// <summary>
        /// Y = eVGM
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = eVGM")]
        public string e_vgm { get; set; }
        /// <summary>
        /// Y = eSO
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = eSO")]
        public string e_so { get; set; }
        /// <summary>
        /// Y = eManifest
        /// </summary>
        [MaxLength(200)]
        [Comment("Y = eManifest")]
        public string e_manifest { get; set; }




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
