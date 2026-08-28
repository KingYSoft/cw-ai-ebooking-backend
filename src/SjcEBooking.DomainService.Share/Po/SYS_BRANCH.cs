using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_BRANCH : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        [MaxLength(200)]
        public string code { get; set; }
        public int is_active { get; set; }

        [MaxLength(200)]
        public string branch_name { get; set; }

        [MaxLength(200)]
        public string address1 { get; set; }

        [MaxLength(200)]
        public string address2 { get; set; }

        [MaxLength(200)]
        public string address3 { get; set; }

        [MaxLength(200)]
        public string city { get; set; }

        [MaxLength(200)]
        public string state { get; set; }

        [MaxLength(200)]
        public string postal_code { get; set; }

        [MaxLength(200)]
        public string country_code { get; set; }

        [MaxLength(200)]
        public string phone { get; set; }

        [MaxLength(200)]
        public string fax { get; set; }

        [MaxLength(200)]
        public string email { get; set; }

        [MaxLength(200)]
        public string home_port { get; set; }

        [MaxLength(200)]
        public string org_code { get; set; }

        [MaxLength(200)]
        public string system_company { get; set; }

        [MaxLength(200)]
        public string accounting_group_code { get; set; }
        /// <summary>
        /// 内部代码，如 GF,FW,WG
        /// </summary>
        [MaxLength(200)]
        public string internal_code { get; set; }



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
        public string invoice_logo { get; set; }
        [MaxLength(200)]
        public string branch_logo { get; set; }

        /// <summary>
        /// 1= VAT
        /// </summary>
        [Comment("1= VAT")]
        public int is_vat { get; set; }

        /// <summary>
        /// 财务 group code
        /// </summary>
        [MaxLength(200)]
        public string finance_group_code { get; set; }
    }
}

