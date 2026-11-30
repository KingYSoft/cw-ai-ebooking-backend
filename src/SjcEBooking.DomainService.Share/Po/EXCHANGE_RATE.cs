
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class EXCHANGE_RATE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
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
        public string exrate_type { get; set; }
        [MaxLength(200)]
        public string exrate_start { get; set; }
        [MaxLength(200)]
        public string exrate_end { get; set; }
        [MaxLength(200)]
        public string exrate_currency { get; set; }
        [MaxLength(200)]
        public string exrate_sys_company { get; set; }
        [MaxLength(200)]
        public string exrate_org_header { get; set; }
        [MaxLength(200)]
        public string exrate_buy_rate { get; set; }
        [MaxLength(200)]
        public string exrate_sell_rate { get; set; }
        public int exrate_is_system { get; set; }



        [MaxLength(200)]
        public string create_user { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }

        [MaxLength(200)]
        public string exrate_from { get; set; }
        [MaxLength(200)]
        public string exrate_to { get; set; }
        [MaxLength(200)]
        public string exrate_period { get; set; }
    }
}
