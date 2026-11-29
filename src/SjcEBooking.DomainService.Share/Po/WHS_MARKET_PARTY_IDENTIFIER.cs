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
  /// 市场表
  /// </summary>
  public class WHS_MARKET_PARTY_IDENTIFIER : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string market_party_pk { get; set; }
    [MaxLength(200)]
    public string identifier_type { get; set; }
    [MaxLength(200)]
    public string identifier_value { get; set; }

    /// <summary>
    /// 1 = primary
    /// </summary>
    public int is_primary { get; set; }
    /// <summary>
    /// 1 = active
    /// </summary>
    public int is_active { get; set; }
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
