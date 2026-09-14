using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  /// <summary>
  /// 业务组。继承的 Id 为 long 主键，审计字段由 AuditedEntity 提供。
  /// 手工建表时需限制 role_type 为 AGENT、CONSIGNEE、SHIPPER，is_active 为 0 或 1，
  /// code 非空且已去除首尾空格并转为大写，(role_type, code) 唯一。
  /// role_type 创建后不可修改；后续保存逻辑需校验此规则及 row_version。
  /// </summary> 
  public class EBOOKING_PARTY_GROUP : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    /// <summary>业务组 GUID，供成员、关联和用户绑定引用。</summary>
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>不可变的业务角色：AGENT、CONSIGNEE 或 SHIPPER。</summary>
    [MaxLength(20)]
    public string role_type { get; set; }

    /// <summary>组代码；保存前去除首尾空格并转大写，同一角色类型内唯一。</summary> 
    [MaxLength(200)]
    public string code { get; set; }

    /// <summary>业务组描述，可为空。</summary>
    [MaxLength(500)]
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
