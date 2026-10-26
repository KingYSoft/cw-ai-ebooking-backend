using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class ORG_DETAIL : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// related org header pk
        /// </summary>
        [MaxLength(200)]
        public string org_header { get; set; }
        /// <summary>
        /// 1: active, 0: inactive
        /// </summary> 
        public int is_active { get; set; }
        public int is_debtor { get; set; }
        public int is_creditor { get; set; }
        [MaxLength(200)]
        public string ap_category { get; set; }
        [MaxLength(200)]
        public string ap_external_creditor_code { get; set; }

        public int? ap_credit_limit { get; set; }
        public int? ap_payment_term_days { get; set; }
        [MaxLength(200)]
        public string ap_payment_terms { get; set; }
        [MaxLength(200)]
        public string ap_withholding_tax { get; set; }
        [MaxLength(200)]
        public string ap_currency { get; set; }
        [MaxLength(200)]
        public string bank_account { get; set; }
        [MaxLength(200)]
        public string ar_category { get; set; }
        [MaxLength(200)]
        public string ar_external_debtor_code { get; set; }

        public int? ar_credit_limit { get; set; }

        public int? ar_temp_credit_limit_increase { get; set; }
        [MaxLength(200)]
        public string ar_temp_credit_limit_increase_expiry { get; set; }

        public int? ar_credit_on_hold { get; set; }

        public int? ar_credit_approved { get; set; }
        [MaxLength(200)]
        public string ar_credit_approved_by { get; set; }

        public int? ar_combined_statement_invoice { get; set; }
        [MaxLength(200)]
        public string ar_credit_rating { get; set; }

        public int? ar_use_settlement_group_credit_limit { get; set; }
        [MaxLength(200)]
        public string ar_account_and_credit_review_due { get; set; }
        [MaxLength(200)]
        public string ar_eft_customs_payment_method { get; set; }

        public int? ar_withholding_tax { get; set; }
        [MaxLength(200)]
        public string ar_currency { get; set; }
        [MaxLength(200)]
        public string ar_client_number { get; set; }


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
        public string ap_creditor_group { get; set; }

        [MaxLength(200)]
        public string ar_debtor_group { get; set; }

        [MaxLength(200)]
        public string controlling_branch { get; set; }

        [MaxLength(200)]
        public string system_company { get; set; }
    }
}
