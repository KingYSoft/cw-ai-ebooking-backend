using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_COMPANY : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        [MaxLength(200)]
        public string code { get; set; }
        public int is_active { get; set; }

        [MaxLength(200)]
        public string name { get; set; }

        [MaxLength(200)]
        public string business_reg_no { get; set; }

        [MaxLength(200)]
        public string business_reg_no2 { get; set; }

        [MaxLength(200)]
        public string customs_registration_no { get; set; }

        [MaxLength(200)]
        public string address1 { get; set; }

        [MaxLength(200)]
        public string address2 { get; set; }

        [MaxLength(200)]
        public string address3 { get; set; }

        [MaxLength(200)]
        public string city { get; set; }

        [MaxLength(200)]
        public string postal_code { get; set; }

        [MaxLength(200)]
        public string state { get; set; }

        [MaxLength(200)]
        public string country_code { get; set; }

        [MaxLength(200)]
        public string phone { get; set; }

        [MaxLength(200)]
        public string fax { get; set; }

        [MaxLength(200)]
        public string email { get; set; }

        [MaxLength(200)]
        public string website { get; set; }

        public int is_gst_registered { get; set; }

        public int is_gst_cash_basis { get; set; }

        public int is_withholding_tax { get; set; }

        public int is_withholding_tax_cash_basis { get; set; }

        [MaxLength(200)]
        public string home_currency { get; set; }

        [MaxLength(200)]
        public string org_code { get; set; }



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

