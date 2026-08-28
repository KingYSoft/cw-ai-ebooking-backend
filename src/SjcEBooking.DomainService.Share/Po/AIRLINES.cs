using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class AIRLINES : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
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
        public string three_char { get; set; }

        [MaxLength(200)]
        public string two_character_code { get; set; }
        [MaxLength(200)]
        public string numeric_code { get; set; }
        [MaxLength(200)]
        public string airline_name1 { get; set; }
        [MaxLength(200)]
        public string airline_name2 { get; set; }
        [MaxLength(200)]
        public string address_line1 { get; set; }
        [MaxLength(200)]
        public string address_line2 { get; set; }
        [MaxLength(200)]
        public string airline_city { get; set; }
        [MaxLength(200)]
        public string airline_state { get; set; }
        [MaxLength(200)]
        public string postcode { get; set; }
        [MaxLength(200)]
        public string airline_country { get; set; }
        [MaxLength(200)]
        public string cass_controlled { get; set; }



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

