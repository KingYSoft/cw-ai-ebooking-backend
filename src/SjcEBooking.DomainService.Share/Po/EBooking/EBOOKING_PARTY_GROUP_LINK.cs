using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  /// <summary>
  /// 业务组之间的一条完整关联。继承的 Id 为 long 主键，并包含创建及修改审计。
  /// 三个端点允许分别为 NULL，但手工建表必须增加 CHECK，要求至少两个端点非 NULL，且非 NULL 值不得为空白。
  /// 各端点需通过禁止级联删除的外键引用 EBOOKING_PARTY_GROUP.pk，并建立各自的查询索引。
  /// 端点角色必须分别匹配 AGENT、CONSIGNEE、SHIPPER；跨表角色校验无法通过普通属性注解或 CHECK 完成，
  /// 后续保存逻辑必须校验，数据库侧若需强制则应单独设计相应约束。
  /// 手工建表需为 (agent_group_pk, consignee_group_pk, shipper_group_pk) 建立无过滤的唯一索引，
  /// NULL 按独立值参与完整元组判重，不能使用 EF 默认的排除 NULL 过滤索引。
  /// 二元与三元关联可以并存，不做前缀清理；修改或删除仅限包含当前组的记录，并保留未变更记录的 PK。
  /// </summary>
  public class EBOOKING_PARTY_GROUP_LINK : CreationAuditedEntity<long>, IPk
  {
    /// <summary>关联记录 GUID。</summary>
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>AGENT 组 GUID，可为 NULL；NULL 不表示所有 Agent。</summary>
    [MaxLength(200)]
    public string agent_group_pk { get; set; }

    /// <summary>CONSIGNEE 组 GUID，可为 NULL；NULL 不表示所有 Consignee。</summary>
    [MaxLength(200)]
    public string consignee_group_pk { get; set; }

    /// <summary>SHIPPER 组 GUID，可为 NULL；NULL 不表示所有 Shipper。</summary>
    [MaxLength(200)]
    public string shipper_group_pk { get; set; }
  }
}
