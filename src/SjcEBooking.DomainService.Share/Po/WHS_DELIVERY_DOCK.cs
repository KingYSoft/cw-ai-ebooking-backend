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
  /// 一个 PORT 下面可以有多个 Delivery Dock
  /// </summary>
  public class WHS_DELIVERY_DOCK : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string dock_code { get; set; }
    [MaxLength(200)]
    public string dock_name { get; set; }
    [MaxLength(1000)]
    public string address { get; set; }
    [MaxLength(200)]
    public string contact { get; set; }
    [MaxLength(200)]
    public string phone { get; set; }
    [MaxLength(1000)]
    public string remarks { get; set; }

    /// <summary>
    /// 1 = active
    /// </summary>
    public int is_active { get; set; }

    /// <summary>
    /// LH / NLH
    /// </summary>
    [MaxLength(200)]
    public string dock_type { get; set; }
    [MaxLength(200)]
    public string warehouse_pk { get; set; }
    [MaxLength(200)]
    public string company_pk { get; set; }
    [MaxLength(200)]
    public string branch_pk { get; set; }
    [MaxLength(200)]
    public string dept_pk { get; set; }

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