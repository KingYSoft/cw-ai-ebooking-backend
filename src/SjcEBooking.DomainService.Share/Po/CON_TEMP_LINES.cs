using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class CON_TEMP_LINES : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {

        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// related JCH_CON_CHARGE PK
        /// </summary>
        [MaxLength(200)]
        public string job_charge_pk { get; set; }

        /// <summary>
        /// 1 = cancelled
        /// </summary>
        public int ttl_is_cancelled { get; set; }
        [MaxLength(200)]
        public string ttl_line_type { get; set; }

        public int? ttl_sequence { get; set; }

        [Column(TypeName = "ntext")]
        public string ttl_desc { get; set; }

        /// <summary>
        /// 税金
        /// </summary>
        [Precision(18, 5)]
        public decimal? ttl_gstvat { get; set; }

        /// <summary>
        /// 税率 税点 eg 0.00, 0.01, 0.03, 0.06
        /// </summary>
        [Precision(18, 5)]
        public decimal? ttl_gstvat_basis { get; set; }
        /// <summary>
        /// tax Code
        /// </summary>
        [MaxLength(200)]
        public string ttl_gstvat_tax_id { get; set; }

        [Precision(18, 5)]
        public decimal? ttl_withholding_tax { get; set; }

        [Precision(18, 5)]
        public decimal? ttl_unit_qty { get; set; }

        [Precision(18, 5)]
        public decimal? ttl_unit_price { get; set; }

        [Precision(18, 5)]
        public decimal? ttl_ts_unit_price { get; set; }

        [Precision(18, 5)]
        public decimal? ttl_ts_amount { get; set; }

        [MaxLength(200)]
        public string ttl_ts_currency { get; set; }

        [Precision(18, 5)]
        public decimal? ttl_home_amount { get; set; }

        [MaxLength(200)]
        public string ttl_home_currency { get; set; }

        [Precision(18, 5)]
        public decimal? ttl_exchange_rate { get; set; }

        public int? ttl_post_period { get; set; }

        [MaxLength(200)]
        public string ttl_post_date { get; set; }

        public int? ttl_reverse_period { get; set; }

        [MaxLength(200)]
        public string ttl_reverse_date { get; set; }

        public int ttl_is_final_charge { get; set; }

        [MaxLength(200)]
        public string ttl_rev_recognition_type { get; set; }

        [MaxLength(200)]
        public string ttl_tth { get; set; }

        /// <summary>
        /// consol pk
        /// </summary>
        [MaxLength(200)]
        public string ttl_job { get; set; }

        [MaxLength(200)]
        public string ttl_charge_code { get; set; }

        [MaxLength(200)]
        public string ttl_company { get; set; }

        [MaxLength(200)]
        public string ttl_department { get; set; }

        [MaxLength(200)]
        public string ttl_branch { get; set; }

        [MaxLength(200)]
        public string ttl_billing_party { get; set; }

        [MaxLength(200)]
        public string ttl_govt_charge_code { get; set; }

        [Precision(18, 5)]
        public decimal? ttl_gstvat_extra { get; set; }

        [MaxLength(200)]
        public string ttl_tax_date { get; set; }

        [MaxLength(200)]
        public string ttl_gb_tax_branch { get; set; }

        [MaxLength(200)]
        [Comment("临时账单号")]
        public string ttl_temp_number { get; set; }

        [MaxLength(200)]
        public string ttl_unit { get; set; }

        [Precision(18, 5)]
        public decimal? ttl_home_invoice_amount { get; set; }
        [MaxLength(200)]
        public string ttl_invoice_currency { get; set; }
        [Precision(18, 5)]
        public decimal? ttl_invoice_exchange { get; set; }

        /// <summary>
        /// related CON_COST PK (展开到 shipment 时关联的子项)
        /// </summary>
        [MaxLength(200)]
        public string cost_pk { get; set; }

        /// <summary>
        /// 自动生成号码，如 AP26000001
        /// </summary>
        [MaxLength(200)]
        public string ttl_consolidated_invoice_ref { get; set; }
        [MaxLength(200)]
        public string ap_invoice_date { get; set; }
        [MaxLength(200)]
        public string ap_tax_invoice_number { get; set; }

        /// <summary>
        /// non-shipment remarks
        /// </summary>
        [Column(TypeName = "ntext")]
        public string ttl_remarks { get; set; }

        /// <summary>
        /// NON-SHP / NON-SHP-FIN
        /// </summary>
        [MaxLength(200)]
        public string non_shipment_type { get; set; }

        /// <summary>
        /// PERIODIC
        /// </summary>
        [MaxLength(200)]
        public string ttl_periodic_type { get; set; }

        [MaxLength(200)]
        public string create_user { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }

        /// <summary>
        /// FDA 专票 / FDB 普票
        /// </summary>
        [MaxLength(200)]
        public string ttl_sub_type { get; set; }

        /// <summary>
        /// 1 = 请求财务付款，并锁住。锁住后只能更新 ap_tax_invoice_number，财务可以解锁，解锁后，才能编辑其他。
        /// </summary>
        public int ttl_ap_is_request_pay_lock { get; set; }
    }
}
