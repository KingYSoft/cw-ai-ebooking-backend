
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// 与 consol 关联下面的 shipment 1 对 1
    /// </summary>
    public class CON_COST : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 0=not cancelled, 1= cancelled
        /// </summary>
        public int is_cancelled { get; set; }

        /// <summary>
        /// order 
        /// </summary>
        public int sequence { get; set; }
        [MaxLength(200)]
        public string charge_code { get; set; }
        [MaxLength(200)]
        public string cost_reference { get; set; }
        [MaxLength(200)]
        public string invoice_number { get; set; }
        [MaxLength(200)]
        public string invoice_date { get; set; }
        [MaxLength(200)]
        public string currency { get; set; }
        [Precision(18, 5)]
        public decimal? ts_cost_amount { get; set; }
        /// <summary>
        /// cost gst amt
        /// cost 税金
        /// </summary>
        [Precision(18, 5)]
        public decimal? ts_gst_amount { get; set; }
        /// <summary>
        /// 税率名称
        /// </summary>
        [MaxLength(200)]
        public string vat_class { get; set; }
        [Precision(18, 5)]
        public decimal? exchange_rate { get; set; }
        [Precision(18, 5)]
        public decimal? home_cost_amount { get; set; }
        [MaxLength(200)]
        public string billing_party_code { get; set; }
        [MaxLength(200)]
        public string apportion_method { get; set; }
        [MaxLength(200)]
        public string payment_date { get; set; }
        [MaxLength(200)]
        public string payment_type { get; set; }
        [MaxLength(200)]
        public string bank_account { get; set; }
        [MaxLength(200)]
        public string tax_id { get; set; }
        [MaxLength(200)]
        public string tth_ar_invoice { get; set; }
        [MaxLength(200)]
        public string tth_ap_invoice { get; set; }
        [MaxLength(200)]
        public string sys_company { get; set; }
        /// <summary>
        /// related  shipment pk
        /// </summary>
        [MaxLength(200)]
        public string parent_id { get; set; }
        /// <summary>
        /// eg. SHP
        /// </summary>
        [MaxLength(200)]
        public string parent_table { get; set; }
        [Column(TypeName = "ntext")]
        public string description { get; set; }
        [MaxLength(200)]
        public string tax_date { get; set; }
        /// <summary>
        /// jch_con_charge  pk
        /// </summary>
        [MaxLength(200)]
        public string consol_cost_owner { get; set; }
        [MaxLength(200)]
        public string rating_behavior { get; set; }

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
        /// shipment pk
        /// </summary>
        [MaxLength(200)]
        public string job_pk { get; set; }
        /// <summary>
        /// consol pk
        /// </summary>
        [MaxLength(200)]
        public string con_pk { get; set; }
        public int? container_count { get; set; }
        [Precision(18, 5)]
        public decimal? ts_sell_amount { get; set; }
        [Precision(18, 5)]
        public decimal? ts_sell_gst_amount { get; set; }
        [Precision(18, 5)]
        public decimal? unit_price { get; set; }
        [MaxLength(200)]
        public string unit { get; set; }
        [Precision(18, 5)]
        public decimal? home_sell_amount { get; set; }
        [Precision(18, 5)]
        public decimal? chargebale_weight { get; set; }
        [Precision(18, 5)]
        public decimal? gross_weight { get; set; }
        [Precision(18, 5)]
        public decimal? cbm { get; set; }
        [MaxLength(200)]
        public string sys_branch { get; set; }
        [MaxLength(200)]
        public string sys_department { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [Precision(18, 5)]
        public decimal? qty { get; set; }

        /// <summary>
        /// 发票金额
        /// </summary>
        [Precision(18, 5)]
        public decimal? invoice_amount { get; set; }

    }
}
