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
    /// 百望 发票状态
    /// </summary>
    public class BAIWANG_INVOICE_LINES : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 0=not cancelled, 1= cancelled
        /// </summary>
        public int is_cancelled { get; set; }

        /// <summary>
        /// 主表关联
        /// </summary>
        [MaxLength(200)]
        public string baiwang_invoice_pk { get; set; }
        /// <summary>
        /// 	原始业务主单
        /// </summary>
        [MaxLength(200)]
        public string tth_pk { get; set; }
        /// <summary>
        /// 来源业务行
        /// </summary>   
        [Column(TypeName = "ntext")]
        public string source_ttl_pk { get; set; }
        /// <summary>
        /// 合并组
        /// </summary>
        [MaxLength(200)]
        public string merge_group { get; set; }
        /// <summary>
        /// 展示行pk（前端行）
        /// </summary>
        [MaxLength(200)]
        public string display_pk { get; set; }
        /// <summary>
        /// 是否合并行
        /// 1 = merged
        /// </summary> 
        public int is_merged { get; set; }
        /// <summary>
        /// 行号
        /// </summary> 
        public int line_no { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        [MaxLength(200)]
        public string item_name { get; set; }
        /// <summary>
        /// 商品编码（税收分类编码）
        /// </summary>
        [MaxLength(200)]
        public string goods_code { get; set; }
        [MaxLength(200)]
        public string charge_code { get; set; }
        /// <summary>
        ///  规格型号
        /// </summary>
        [MaxLength(200)]
        public string spec_model { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        [MaxLength(200)]
        public string unit { get; set; }
        /// <summary>
        /// 数量    
        /// </summary> 
        public int? qty { get; set; }
        /// <summary>
        ///  单价
        /// </summary> 
        [Precision(18, 5)]
        public decimal? unit_price { get; set; }

        /// <summary>
        ///不含税金额
        /// </summary>
        [Precision(18, 5)]
        public decimal? amount { get; set; }

        /// <summary>
        /// 税率
        /// </summary>
        [Precision(18, 5)]
        public decimal? tax_rate { get; set; }

        /// <summary>
        /// 税额
        /// </summary>
        [Precision(18, 5)]
        public decimal? tax_amount { get; set; }

        /// <summary>
        /// 价税合计
        /// </summary>
        [Precision(18, 5)]
        public decimal? amount_with_tax { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        [MaxLength(200)]
        public string currency { get; set; }

        /// <summary>
        ///   来源job
        /// </summary>
        [MaxLength(200)]
        public string job_pk { get; set; }
        [MaxLength(200)]
        public string billing_party { get; set; }
        [MaxLength(200)]
        public string branch_pk { get; set; }
        [MaxLength(200)]
        public string company_pk { get; set; }
        [MaxLength(200)]
        public string department_pk { get; set; }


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
