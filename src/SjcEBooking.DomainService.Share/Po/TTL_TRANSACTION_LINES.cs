using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class TTL_TRANSACTION_LINES : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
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

        [Precision(18, 5)]
        public decimal? ttl_home_invoice_amount { get; set; }
        [MaxLength(200)]
        public string ttl_invoice_currency { get; set; }
        [Precision(18, 5)]
        public decimal? ttl_invoice_exchange { get; set; }

        /// <summary>
        /// VAT发票号，对应 tth_tax_invoice_number
        /// </summary>
        [MaxLength(200)]
        public string ttl_vat_invoice_no { get; set; }
        /// <summary>
        /// SOURCE / DISPLAY
        /// SOURCE 原始行 -> ttl_vat_display_line_pk -> DISPLAY 展示行
        /// DISPLAY 展示行 -> ttl_vat_source_pks / ttl_vat_merge_group -> SOURCE 原始行
        /// </summary>
        [MaxLength(200)]
        public string ttl_vat_line_role { get; set; }
        /// <summary>
        /// 合并组GUID
        /// </summary>
        [MaxLength(200)]
        public string ttl_vat_merge_group { get; set; }
        /// <summary>
        /// 原始行对应的展示行pk
        /// 可以直接知道自己被合并到了哪一条发票展示行
        /// </summary>
        [MaxLength(200)]
        public string ttl_vat_display_line_pk { get; set; }
        /// <summary>
        /// 仅DISPLAY行使用，记录来源原始行pk列表
        /// </summary>
        [Column(TypeName = "ntext")]
        public string ttl_vat_source_pks { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        [MaxLength(200)]
        public string ttl_vat_item_name { get; set; }
        /// <summary>
        /// 规格型号
        /// </summary>
        [MaxLength(200)]
        public string ttl_vat_spec_model { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        [MaxLength(200)]
        public string ttl_vat_unit { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        [Precision(18, 5)]
        public decimal? ttl_vat_tax_rate { get; set; }
        /// <summary>
        /// 税额
        /// </summary>
        [Precision(18, 5)]
        public decimal? ttl_vat_tax_amount { get; set; }
        /// <summary>
        /// con_temp_lines 或者 ttl_temp_lines 的 pk
        /// </summary>
        public string temp_line_pk { get; set; }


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
        public string ttl_matching_date { get; set; }

        [MaxLength(200)]
        public string ttl_account_period { get; set; }
    }
}

