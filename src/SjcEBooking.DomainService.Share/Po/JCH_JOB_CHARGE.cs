using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class JCH_JOB_CHARGE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// job_job pk
        /// </summary>
        [MaxLength(200)]
        public string jch_job { get; set; }

        [MaxLength(200)]
        public string jch_department { get; set; }

        [MaxLength(200)]
        public string jch_branch { get; set; }

        [MaxLength(200)]
        public string jch_company { get; set; }

        [MaxLength(200)]
        public string jch_jh_internal_job { get; set; }

        [MaxLength(200)]
        public string jch_ge_internal_dept { get; set; }

        [MaxLength(200)]
        public string jch_gb_internal_branch { get; set; }

        [MaxLength(200)]
        public string jch_charge_code { get; set; }

        [Column(TypeName = "ntext")]
        public string jch_charge_desc { get; set; }

        [MaxLength(200)]
        public string jch_cost_account { get; set; }

        [Precision(18, 5)]
        public decimal? jch_cost_rated { get; set; }
        public int? jch_cost_rating_override { get; set; }

        [Precision(18, 5)]
        public decimal? jch_ts_cost_amt { get; set; }

        [Precision(18, 5)]
        public decimal? jch_agent_declared_cost_amt { get; set; }

        [Precision(18, 5)]
        public decimal? jch_home_cost_amt { get; set; }

        [MaxLength(200)]
        public string jch_cost_currency { get; set; }

        [Precision(18, 5)]
        public decimal? jch_ts_cost_ex_rate { get; set; }

        /// <summary>
        /// AP
        /// tax Code , eg EXEMPT, VAT1, VAT1, VAT6
        /// </summary>
        [MaxLength(200)]
        public string jch_at_cost_gst_rate { get; set; }
        /// <summary>
        /// AP
        /// 税率 税点
        /// 对应 tax Code value, eg. 0.0000, 0.01, 0.03, 0.06
        /// </summary>
        [Precision(18, 5)]
        public decimal? jch_at_cost_gst_rate_value { get; set; }
        /// <summary>
        /// AP 税金
        /// </summary>

        [Precision(18, 5)]
        public decimal? jch_ts_cost_gst_amt { get; set; }

        [MaxLength(200)]
        public string jch_a9_cost_vat_class { get; set; }

        [Precision(18, 5)]
        public decimal? jch_aw_cost_wht_rate { get; set; }
        [Precision(18, 5)]
        public decimal? jch_ts_cost_wht_amt { get; set; }

        [Precision(18, 5)]
        public decimal? jch_estimated_cost { get; set; }

        [MaxLength(200)]
        public string jch_ap_line_posting_status { get; set; }

        [MaxLength(200)]
        public string jch_cost_reference { get; set; }

        [MaxLength(200)]
        public string jch_ap_invoice_num { get; set; }

        [MaxLength(200)]
        public string jch_ap_invoice_date { get; set; }

        public int? jch_ap_number_of_supporting_documents { get; set; }

        [MaxLength(200)]
        public string jch_payment_date { get; set; }

        [MaxLength(200)]
        public string jch_payment_type { get; set; }

        [MaxLength(200)]
        public string jch_cheque_no { get; set; }

        [MaxLength(200)]
        public string jch_al_ap_line { get; set; }

        public int? jch_declared_os_cost_amt { get; set; }

        public int? jch_pro_forma_cost { get; set; }

        [MaxLength(200)]
        public string jch_sell_account { get; set; }

        [MaxLength(200)]
        public string jch_sell_invoice_address { get; set; }

        [MaxLength(200)]
        public string jch_sell_invoice_contact { get; set; }

        [MaxLength(200)]
        public string jch_sell_currency { get; set; }

        [Precision(18, 5)]
        public decimal? jch_ts_sell_ex_rate { get; set; }

        [Precision(18, 5)]
        public decimal? jch_ts_sell_amt { get; set; }

        [MaxLength(200)]
        public string jch_a9_sell_vat_class { get; set; }

        public int? jch_agent_declared_sell_amt { get; set; }

        [Precision(18, 5)]
        public decimal? jch_home_sell_amt { get; set; }

        [Precision(18, 5)]
        public decimal? jch_sell_rated { get; set; }

        public int? jch_sell_rating_override { get; set; }

        /// <summary>
        /// AR
        /// tax Code , eg EXEMPT, VAT1, VAT1, VAT6
        /// </summary>
        [MaxLength(200)]
        public string jch_at_sell_gst_rate { get; set; }

        /// <summary>
        /// AR
        /// 税率 税点
        /// 对应 tax Code value, eg. 0.0000, 0.01, 0.03, 0.06
        /// </summary>
        [Precision(18, 5)]
        public decimal? jch_at_sell_gst_rate_value { get; set; }

        [Precision(18, 5)]
        public decimal? jch_aw_sell_wht_rate { get; set; }

        public int? jch_ts_sell_wht_amt { get; set; }

        [MaxLength(200)]
        public string jch_sell_reference { get; set; }

        [MaxLength(200)]
        public string jch_al_ar_line { get; set; }

        [MaxLength(200)]
        public string jch_al_cfx_line { get; set; }

        public int? jch_estimated_revenue { get; set; }

        public int jch_is_included_in_profit_share { get; set; }

        [MaxLength(200)]
        public string jch_charge_type { get; set; }

        public int? jch_margin_percentage { get; set; }

        public int? jch_ar_number_of_supporting_documents { get; set; }

        [MaxLength(200)]
        public string jch_invoice_type { get; set; }
        public int? jch_pro_forma_revenue { get; set; }

        public int? jch_prevent_invoice_print_grouping { get; set; }
        public int? jch_display_sequence { get; set; }

        [MaxLength(200)]
        public string jch_ar_line_posting_status { get; set; }

        [MaxLength(200)]
        public string jch_order_reference { get; set; }

        [MaxLength(200)]
        public string jch_op_product { get; set; }
        [Precision(18, 5)]
        public decimal? jch_product_quantity { get; set; }

        [MaxLength(200)]
        public string jch_e6 { get; set; }

        [MaxLength(200)]
        public string jch_cost_govt_charge_code { get; set; }

        [MaxLength(200)]
        public string jch_e6_gateway_sell_header { get; set; }

        [MaxLength(200)]
        public string jch_jch_revenue_line { get; set; }

        [MaxLength(200)]
        public string jch_line_type { get; set; }

        [MaxLength(200)]
        public string jch_sell_govt_charge_code { get; set; }

        [MaxLength(200)]
        public string jch_cost_tax_date { get; set; }

        [MaxLength(200)]
        public string jch_sell_tax_date { get; set; }

        public int jch_is_cost_tax_amount_overridden { get; set; }

        [MaxLength(200)]
        public string jch_ap_document_received_date { get; set; }

        [MaxLength(200)]
        public string jch_cost_supply_type { get; set; }

        [MaxLength(200)]
        public string jch_sell_supply_type { get; set; }

        [MaxLength(200)]
        public string jch_cal_ap_line { get; set; }

        [MaxLength(200)]
        public string jch_cal_ar_line { get; set; }

        [MaxLength(200)]
        public string jch_gb_cost_tax_branch { get; set; }

        [MaxLength(200)]
        public string jch_gb_sell_tax_branch { get; set; }

        public int jch_is_ap_cash_advance { get; set; }

        public int jch_is_ar_cash_advance { get; set; }

        public int jch_is_spot_cost { get; set; }

        /// <summary>
        /// 草稿箱锁定状态：0-未锁定，1-已锁定（已生成草稿），2-已过账，3-已核销，4-已取消
        /// </summary>
        [DefaultValue(0)]
        public int jch_is_locked { get; set; }

        public int jch_sort_num { get; set; }

        [MaxLength(200)]
        public string jch_unit { get; set; }

        [Precision(18, 5)]
        public decimal? jch_sell_home_invoice_amount { get; set; }
        [MaxLength(200)]
        public string jch_sell_invoice_currency { get; set; }
        [Precision(18, 5)]
        public decimal? jch_sell_invoice_exchange { get; set; }
        /// <summary>
        /// AR 税金
        /// </summary>
        [Precision(18, 5)]
        public decimal? jch_ts_sell_gst_amt { get; set; }
        /// <summary>
        /// AP
        /// </summary>
        [Precision(18, 5)]
        public decimal? jch_cost_home_invoice_amount { get; set; }
        /// <summary>
        /// AP
        /// </summary>
        [MaxLength(200)]
        public string jch_cost_invoice_currency { get; set; }
        /// <summary>
        /// AP
        /// </summary>
        [Precision(18, 5)]
        public decimal? jch_cost_invoice_exchange { get; set; }

        /// <summary>
        /// NON-SHP / NON-SHP-FIN
        /// </summary>
        [MaxLength(200)]
        public string non_shipment_type { get; set; }
        /// <summary>
        /// PERIODIC
        /// </summary>
        [MaxLength(200)]
        public string jch_periodic_type { get; set; }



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

