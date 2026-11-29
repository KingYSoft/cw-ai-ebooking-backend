using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class COUNTRY : AuditedEntity<long>, ICreateUser, ILastModifyUser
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
        public string code { get; set; }

        /// <summary>
        /// 1 = System
        /// </summary>
        [Comment("1 = System")]
        public int is_system { get; set; }

        [MaxLength(500)]
        public string desc { get; set; }
        [MaxLength(200)]
        public string country_dialing_code { get; set; }
        [MaxLength(200)]
        public string address_formatting_rule { get; set; }
        [MaxLength(200)]
        public string postcode_validation_rule { get; set; }
        [MaxLength(200)]
        public string state_province_validation_rule { get; set; }
        [MaxLength(200)]
        public string rx_nk_local_currency { get; set; }
        [MaxLength(200)]
        public string rx_nk_air_waybill_currency { get; set; }
        [MaxLength(200)]
        public string iso_alpha3_code { get; set; }

        [MaxLength(200)]
        public string create_user { get; set; }
        [MaxLength(200)]
        public string last_modify_user { get; set; }
    }
}
