using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class TTH_TRANSACTION_HEADER : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// AP invoice ref
        /// </summary>
        [MaxLength(200)]
        public string tth_consolidated_invoice_ref { get; set; }

        /// <summary>
        /// related 业务中的编号
        /// </summary>
        [MaxLength(200)]
        public string tth_job_number { get; set; }

        /// <summary>
        /// AR / AP
        /// </summary>
        [MaxLength(200)]
        public string tth_ledger { get; set; }

        /// <summary>
        /// INV
        /// </summary>
        [MaxLength(200)]
        public string tth_type { get; set; }

        [MaxLength(200)]
        public string tth_sub_type { get; set; }

        /// <summary>
        /// invoice Number
        /// </summary>
        [MaxLength(200)]
        public string tth_number { get; set; }

        [MaxLength(200)]
        public string tth_reference { get; set; }

        [Column(TypeName = "ntext")]
        public string tth_desc { get; set; }

        [MaxLength(200)]
        public string tth_invoice_date { get; set; }

        [MaxLength(200)]
        public string tth_due_date { get; set; }

        [Precision(18, 5)]
        public decimal? tth_invoice_amount { get; set; }

        /// <summary>
        /// 税金
        /// </summary>
        [Precision(18, 5)]
        public decimal? tth_gst_amount { get; set; }

        [Precision(18, 5)]
        public decimal? tth_withholding_tax { get; set; }

        [Precision(18, 5)]
        public decimal? tth_ts_total { get; set; }
        /// <summary>
        /// 本地货币总金额
        /// </summary>

        [Precision(18, 5)]
        public decimal? tth_home_total { get; set; }

        [MaxLength(200)]
        public string tth_ts_currency { get; set; }

        [Precision(18, 5)]
        public decimal? tth_exchange_rate { get; set; }

        public int? tth_age_period { get; set; }

        public int? tth_post_period { get; set; }

        [MaxLength(200)]
        public string tth_post_date { get; set; }

        [MaxLength(200)]
        public string tth_category { get; set; }

        [MaxLength(200)]
        public string tth_payment_method { get; set; }

        [MaxLength(200)]
        public string tth_receipt_type { get; set; }

        public int? tth_invoice_approved { get; set; }

        [MaxLength(200)]
        public string tth_fully_paid_date { get; set; }

        public int? tth_invoice_printed { get; set; }

        public int tth_is_cancelled { get; set; }

        [Precision(18, 5)]
        public decimal? tth_outstanding_amount { get; set; }

        [Precision(18, 5)]
        public decimal? tth_ts_outstanding_amount { get; set; }

        public int? tth_transaction_created_by_matching { get; set; }

        [MaxLength(200)]
        public string tth_invoice_term { get; set; }

        public int? tth_invoice_term_days { get; set; }

        [MaxLength(200)]
        public string tth_requisition_date { get; set; }

        [MaxLength(200)]
        public string tth_requisition_status { get; set; }

        [MaxLength(200)]
        public string tth_bank { get; set; }

        [MaxLength(200)]
        public string tth_billing_party { get; set; }

        [MaxLength(200)]
        public string tth_invoice_address { get; set; }

        [MaxLength(200)]
        public string tth_invoice_contact { get; set; }

        /// <summary>
        /// job_job pk
        /// </summary>
        [MaxLength(200)]
        public string tth_job { get; set; }

        [MaxLength(200)]
        public string tth_branch { get; set; }

        [MaxLength(200)]
        public string tth_company { get; set; }

        [MaxLength(200)]
        public string tth_department { get; set; }

        [MaxLength(200)]
        public string tth_invoice_statement { get; set; }

        [MaxLength(200)]
        public string tth_compliance_document_date { get; set; }

        [MaxLength(200)]
        public string tth_audited_by { get; set; }

        [MaxLength(200)]
        public string tth_approved_by { get; set; }

        [MaxLength(200)]
        public string tth_invoice_payment_reference_code { get; set; }

        [Precision(18, 5)]
        public decimal? tth_home_tax_amount_other_taxes { get; set; }

        [Precision(18, 5)]
        public decimal? tth_ts_tax_amount_other_taxes { get; set; }

        [MaxLength(200)]
        public string tth_document_received_date { get; set; }

        [MaxLength(200)]
        public string tth_match_status { get; set; }

        [MaxLength(200)]
        public string tth_match_status_reason_code { get; set; }

        [MaxLength(200)]
        public string tth_gb_tax_branch { get; set; }

        [MaxLength(200)]
        public string tth_ctth_cash_advance_request_header { get; set; }

        [Precision(18, 5)]
        public decimal? tth_override_exchange_rate { get; set; }

        [MaxLength(200)]
        public string tth_create_branch { get; set; }

        [MaxLength(200)]
        public string tth_create_department { get; set; }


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
        public string tth_matching_date { get; set; }

        /// <summary>
        /// 账单金额，由 tth_invoice_currency 汇率，tth_home_total。转换
        /// 去除税金后
        /// </summary>
        [Precision(18, 5)]
        public decimal? tth_home_invoice_amount { get; set; }
        /// <summary>
        /// 账单货币
        /// </summary>
        [MaxLength(200)]
        public string tth_invoice_currency { get; set; }
        /// <summary>
        /// 汇率，账单汇率
        /// </summary>
        [Precision(18, 5)]
        public decimal? tth_invoice_exchange { get; set; }
        [MaxLength(200)]
        public string tth_tax_invoice_number { get; set; }
        /// <summary>
        ///  Draft（create操作） / Invoiced(submit)/ Red-stamped(操作红冲)
        /// </summary>
        [MaxLength(200)]
        public string tth_vat_status { get; set; }
        /// <summary>
        /// 是否有合并行
        /// 1=merge
        /// </summary>
        public int tth_vat_has_merge { get; set; }
        /// <summary>
        /// 百望 发票 流水号
        /// </summary>
        [MaxLength(200)]
        public string tth_baiwang_serial_no { get; set; }
        /// <summary>
        /// 百望 发票 红冲 流水号
        /// </summary>
        [MaxLength(200)]
        public string tth_baiwang_red_serial_no { get; set; }

        /// <summary>
        /// 是否 做过 ap allocated
        /// GeneratedFromAR = 这条 来自 ar allocate
        /// Allocated = 这条 AR 已经做了 allocate
        /// Unallocate = 这条 AR 等待分配
        /// 空 = 这条 AR 等待分配
        /// </summary>
        [MaxLength(200)]
        public string tth_allocated_status { get; set; }
        /// <summary>
        /// ap = source ar tth pk
        /// ar = target ap tth pk
        /// </summary>
        [MaxLength(200)]
        public string tth_allocated_ap_tth { get; set; }

        public DateTime? tth_allocated_time { get; set; }

        /// <summary>
        /// non-shipment remarks
        /// </summary>
        [Column(TypeName = "ntext")]
        public string tth_remarks { get; set; }

        /// <summary>
        /// NON-SHP / NON-SHP-FIN
        /// </summary>
        [MaxLength(200)]
        public string non_shipment_type { get; set; }
        /// <summary>
        /// PERIODIC
        /// </summary>
        [MaxLength(200)]
        public string tth_periodic_type { get; set; }
        [MaxLength(200)]
        public string tth_transaction_date { get; set; }

        [MaxLength(200)]
        public string tth_account_period { get; set; }
    }
}

