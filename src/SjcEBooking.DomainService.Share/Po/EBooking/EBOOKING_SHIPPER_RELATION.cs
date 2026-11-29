using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  /// <summary>
  ///
  /// </summary>
  public class EBOOKING_SHIPPER_RELATION : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    /// <summary>业务组 GUID，供成员、关联和用户绑定引用。</summary>
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string shipper_org_header_pk { get; set; }

    [MaxLength(200)]
    public string shipper_code { get; set; }
    [MaxLength(200)]
    public string shipper_name { get; set; }

    /// <summary>业务组描述，可为空。</summary>
    [MaxLength(1000)]
    public string description { get; set; }

    /// <summary>启用状态：1 启用，0 停用；数据库列为 int。</summary>
    public int is_active { get; set; } = 1;


    /// <summary>创建用户显示名称。</summary>
    [MaxLength(200)]
    public string create_user { get; set; }

    /// <summary>最后修改用户显示名称。</summary>
    [DisableAuditing]
    [MaxLength(200)]
    public string last_modify_user { get; set; }

    /// <summary>最后修改时间。</summary>
    [DisableAuditing]
    public new DateTime? LastModificationTime { get; set; }

    /// <summary>最后修改用户的内部 Id。</summary>
    [DisableAuditing]
    public new long? LastModifierUserId { get; set; }
  }
}
