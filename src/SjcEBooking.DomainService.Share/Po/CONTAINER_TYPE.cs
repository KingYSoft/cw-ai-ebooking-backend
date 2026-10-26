using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class CONTAINER_TYPE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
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
        [MaxLength(1000)]
        public string description { get; set; }


        [MaxLength(200)]
        public string mode { get; set; }
        [MaxLength(200)]
        public string container_type { get; set; }
        [MaxLength(200)]
        public string iata_class { get; set; }


        [Precision(18, 5)]
        public decimal? teu { get; set; }
        [Precision(18, 5)]
        public decimal? height { get; set; }
        [Precision(18, 5)]
        public decimal? length { get; set; }
        [Precision(18, 5)]
        public decimal? width { get; set; }
        [Precision(18, 5)]
        public decimal? gross_weight { get; set; }
        [Precision(18, 5)]
        public decimal? tare_weight { get; set; }
        [Precision(18, 5)]
        public decimal? capacity_m3 { get; set; }


        /// <summary>
        /// 1 = iso
        /// </summary>
        [Comment("1 = ISO")]
        public int iso { get; set; }
        [MaxLength(200)]
        public string iso_type { get; set; }
        [MaxLength(200)]
        public string iso_size { get; set; }
        [MaxLength(1000)]
        public string iso_description { get; set; }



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
