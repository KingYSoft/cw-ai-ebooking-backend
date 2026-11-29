

using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class JCH_CHARGE_TEMPLATE_LINE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }
    /// <summary>
    /// 关联 JCH_CHARGE_TEMPLATE pk
    /// </summary>
    [MaxLength(200)]
    public string charge_template_pk { get; set; }
    /// <summary>
    /// 序号
    /// </summary>
    public int? seq { get; set; }
    [MaxLength(200)]
    public string charge_code { get; set; }
    [Column(TypeName = "ntext")]
    public string charge_desc { get; set; }
    [MaxLength(200)]
    public string currency { get; set; }
    [Precision(18, 5)]
    public decimal? unit_price { get; set; }
    [MaxLength(200)]
    public string unit { get; set; }
    [Precision(18, 5)]
    public decimal? qty { get; set; }
    /// <summary>
    /// tax Code , eg EXEMPT, VAT1, VAT1, VAT6
    /// </summary>
    public string vat_class { get; set; }
    /// <summary>
    /// 对应 tax Code value, eg. 0.0000, 0.01, 0.03, 0.06
    /// </summary>
    [Precision(18, 5)]
    public decimal? vat_rate { get; set; }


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
