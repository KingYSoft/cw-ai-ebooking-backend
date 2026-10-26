using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class BAIWANG_ACCOUNT : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        public int is_active { get; set; }

        [MaxLength(200)]
        public string branch_pk { get; set; }
        [MaxLength(200)]
        public string department_pk { get; set; }
        [MaxLength(200)]
        public string company_pk { get; set; }
        [MaxLength(200)]
        public string city { get; set; }
        [MaxLength(200)]
        public string company_name { get; set; }
        [MaxLength(200)]
        public string company_tax_no { get; set; }
        [MaxLength(200)]
        public string email { get; set; }
        [MaxLength(200)]
        public string digital_account { get; set; }
        [MaxLength(200)]
        public string base_url { get; set; }
        [MaxLength(200)]
        public string app_key { get; set; }
        [MaxLength(200)]
        public string app_secret { get; set; }
        [MaxLength(200)]
        public string user_name { get; set; }
        [MaxLength(200)]
        public string password { get; set; }
        [MaxLength(200)]
        public string org_auth_code { get; set; }
        [MaxLength(200)]
        public string salt_value { get; set; }
        [MaxLength(200)]
        public string callback_url { get; set; }

        public int is_production { get; set; }
        [MaxLength(200)]
        public string simulated_tax_no { get; set; }

        [MaxLength(1000)]
        public string remarks { get; set; }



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
