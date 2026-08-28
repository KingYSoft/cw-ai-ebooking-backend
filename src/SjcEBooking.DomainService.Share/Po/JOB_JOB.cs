using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class JOB_JOB : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// table pk
        /// </summary>
        [MaxLength(200)]
        public string job_parent_id { get; set; }
        /// <summary>
        /// table code eg. SHP
        /// </summary>
        [MaxLength(200)]
        public string job_parent_table_code { get; set; }

        public int job_is_active { get; set; }

        [MaxLength(200)]
        public string job_job_num { get; set; }

        [MaxLength(200)]
        public string job_job_local_reference { get; set; }

        [MaxLength(200)]
        public string job_ar_invoice_reference { get; set; }

        [MaxLength(200)]
        public string job_quote_number { get; set; }

        [MaxLength(200)]
        public string job_status { get; set; }

        [MaxLength(200)]
        public string job_direction { get; set; }

        [MaxLength(200)]
        public string job_open_date { get; set; }

        [MaxLength(200)]
        public string job_close_date { get; set; }

        [MaxLength(200)]
        public string job_revenue_recognized_date { get; set; }

        public int job_is_profit_share_posted { get; set; }

        [MaxLength(200)]
        public string job_local_charges_addr { get; set; }

        [MaxLength(200)]
        public string job_local_billing_contact { get; set; }

        [MaxLength(200)]
        public string job_agent_collect_addr { get; set; }

        [MaxLength(200)]
        public string job_profit_share_invoice { get; set; }

        [MaxLength(200)]
        public string job_branch { get; set; }

        [MaxLength(200)]
        public string job_department { get; set; }

        [MaxLength(200)]
        public string job_company { get; set; }

        [MaxLength(200)]
        public string job_rep_sales { get; set; }

        [MaxLength(200)]
        public string job_rep_ops { get; set; }

        [MaxLength(200)]
        public string job_rep_cs { get; set; }


        [MaxLength(200)]
        public string job_hold_reason { get; set; }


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

