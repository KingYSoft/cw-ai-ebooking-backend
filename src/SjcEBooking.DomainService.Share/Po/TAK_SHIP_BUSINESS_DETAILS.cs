

using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class TAK_SHIP_BUSINESS_DETAILS : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// TAK_SHIP_BUSINESS PK
        /// </summary>
        [Comment("TAK_SHIP_BUSINESS PK")]
        [MaxLength(36)]
        public string tak_ship_pk { get; set; }

        [MaxLength(200)]
        public string start_port_initial_draught { get; set; }
        [MaxLength(200)]
        public string start_port_restart_draught { get; set; }
        [MaxLength(200)]
        public string start_port { get; set; }
        [MaxLength(200)]
        public string start_port_cn_name { get; set; }
        [MaxLength(200)]
        public string start_port_country_name { get; set; }
        [MaxLength(200)]
        public string start_port_country_cn_name { get; set; }
        [MaxLength(200)]
        public string start_time { get; set; }
        [MaxLength(200)]
        public string end_port { get; set; }
        [MaxLength(200)]
        public string end_port_cn_name { get; set; }
        [MaxLength(200)]
        public string end_port_country_name { get; set; }
        [MaxLength(200)]
        public string end_port_country_cn_name { get; set; }
        [MaxLength(200)]
        public string end_time { get; set; }
        [MaxLength(200)]
        public string time_long { get; set; }
        [MaxLength(200)]
        public string time_speed_array { get; set; }
        [MaxLength(200)]
        public string max_speed { get; set; }
        [MaxLength(200)]
        public string medium_speed { get; set; }
        [MaxLength(200)]
        public string voyage { get; set; }
        [MaxLength(200)]
        public string time_array { get; set; }
        [MaxLength(200)]
        public string speed_array { get; set; }
        [MaxLength(200)]
        public string eta_flag { get; set; }
        [MaxLength(200)]
        public string start_port_code { get; set; }
        [MaxLength(200)]
        public string end_port_code { get; set; }
        [MaxLength(200)]
        public string start_port_id { get; set; }
        [MaxLength(200)]
        public string end_port_id { get; set; }
        [MaxLength(200)]
        public string draught { get; set; }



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
