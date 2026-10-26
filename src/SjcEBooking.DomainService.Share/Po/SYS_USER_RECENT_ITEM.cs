using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class SYS_USER_RECENT_ITEM : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// related table ,eg. shipment => SHP
    /// </summary>

    [MaxLength(200)]
    public string parent_table { get; set; }
    /// <summary>
    /// related table pk ,eg. shipment.pk
    /// </summary>
    [MaxLength(200)]
    public string related_key { get; set; }

    /// <summary>
    /// user pk
    /// </summary>
    [MaxLength(200)]
    public string user_key { get; set; }

    /// <summary>
    /// 唯一单号，来自对应的业务
    /// </summary>
    [MaxLength(200)]
    public string ref_number { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    [MaxLength(1000)]
    public string description { get; set; }
    /// <summary>
    /// 最新访问时间
    /// </summary>
    public DateTime last_visited_time { get; set; }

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
