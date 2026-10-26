using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  /// <summary>
  /// 暂停使用，不用了
  /// </summary>
  [Obsolete]
  public class EBOOKING_PARTY_ROLE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }
    [MaxLength(200)]
    public string code { get; set; }

    [Column(TypeName = "ntext")]
    public string description { get; set; }
    /// <summary>
    /// 1 启用，0 停用
    /// </summary>
    public int is_active { get; set; }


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
