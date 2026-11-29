
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class TAX_ID : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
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
        public string tax_code { get; set; }
        [MaxLength(1000)]
        public string tax_desc { get; set; }
        [MaxLength(200)]
        public string tax_type { get; set; }
        [MaxLength(200)]
        public string tax_extra_type { get; set; }
        [MaxLength(200)]
        public string tax_country { get; set; }
        [MaxLength(200)]
        public string tax_vat_class { get; set; }
        [MaxLength(200)]
        public string tax_system_code { get; set; }


        [MaxLength(200)]
        public string create_user { get; set; }
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [Precision(18, 5)]
        public decimal? tax_rate { get; set; }
    }
}
