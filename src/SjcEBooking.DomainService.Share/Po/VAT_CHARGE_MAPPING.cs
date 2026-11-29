using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class VAT_CHARGE_MAPPING : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 1 = active
        /// </summary>
        public int is_active { get; set; }
        [MaxLength(200)]
        public string sys_branch { get; set; }
        [MaxLength(200)]
        public string sys_company { get; set; }
        [MaxLength(200)]
        public string sys_dept { get; set; }
        /// <summary>
        /// 商品映射名称
        /// </summary>
        [MaxLength(200)]
        public string charge_code { get; set; }
        /// <summary>
        /// related pk
        /// </summary>
        [MaxLength(200)]
        public string charge_code_pk { get; set; }
        [MaxLength(200)]
        public string local_charge_desc { get; set; }
        [MaxLength(200)]
        public string commodity_desc { get; set; }
        /// <summary>
        /// 税收分类编码/商品编码
        /// </summary>
        [MaxLength(200)]
        public string tax_classification_code { get; set; }
        [MaxLength(200)]
        public string tax_classification_desc { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        [Precision(18, 5)]
        public decimal? tax_rate { get; set; }
        [MaxLength(200)]
        public string tax_local_desc { get; set; }
        [MaxLength(200)]
        public string unit_local_desc { get; set; }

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
