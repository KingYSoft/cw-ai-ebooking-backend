using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  /// <summary>
  /// 用户业务组绑定，与系统权限组独立。继承的 Id 为 long 主键，并包含创建及修改审计。
  /// 手工建表时需设置 user_pk 到 EBOOKING_SYS_USER.pk、group_pk 到 EBOOKING_PARTY_GROUP.pk 的外键，
  /// 禁止级联删除，并保证 (user_pk, group_pk) 唯一；group_pk 需建立反向查询索引。
  /// </summary>
  public class EBOOKING_SYS_USER_PARTY_GROUP : CreationAuditedEntity<long>, IPk
  {
    /// <summary>用户绑定记录 GUID；未变更的绑定应保留原 PK。</summary>
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>用户 GUID，引用 EBOOKING_SYS_USER.pk。</summary> 
    [MaxLength(200)]
    public string user_pk { get; set; }

    /// <summary>业务组 GUID，引用 EBOOKING_PARTY_GROUP.pk。</summary> 
    [MaxLength(200)]
    public string group_pk { get; set; }
  }
}
