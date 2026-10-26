using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class JCH_CHARGE_TEMPLATE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// 1 = cancelled
    /// </summary>
    public int is_cancelled { get; set; }

    [MaxLength(200)]
    public string name { get; set; }

    /// <summary>
    /// AP / AR
    /// </summary>
    [MaxLength(200)]
    public string ledger { get; set; }

    /// <summary>
    /// SHIPPER / CONSINGEE / AGENT
    /// </summary>
    [MaxLength(200)]
    public string org_code_type { get; set; }
    /// <summary>
    /// 精确指定 
    /// creditor / debtor
    /// </summary>
    [MaxLength(200)]
    public string org_code { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    [Column(TypeName = "ntext")]
    public string remarks { get; set; }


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
