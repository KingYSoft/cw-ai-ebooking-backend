using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  /// <summary>
  /// 业务组组织成员。继承的 Id 为 long 主键，并包含创建及修改审计。
  /// 手工建表时需设置 group_pk 到 EBOOKING_PARTY_GROUP.pk、org_header_pk 到 ORG_HEADER.pk 的外键，
  /// 禁止级联删除，并保证 (group_pk, org_header_pk) 唯一；org_header_pk 需建立反向查询索引。
  /// </summary> 
  public class EBOOKING_PARTY_GROUP_ORG : CreationAuditedEntity<long>, IPk
  {
    /// <summary>成员记录 GUID；未变更的成员应保留原 PK。</summary>
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>所属业务组 GUID，引用 EBOOKING_PARTY_GROUP.pk。</summary> 
    [MaxLength(200)]
    public string group_pk { get; set; }

    /// <summary>组织 GUID，引用 ORG_HEADER.pk。</summary> 
    [MaxLength(200)]
    public string org_header_pk { get; set; }
  }
}
