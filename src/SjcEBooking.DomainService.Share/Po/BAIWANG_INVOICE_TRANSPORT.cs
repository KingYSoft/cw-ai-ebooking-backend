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
  /// 百望 发票状态
  /// </summary>
  public class BAIWANG_INVOICE_TRANSPORT : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// 关联 VAT 发票主表 BAIWANG_INVOICE.pk
    /// </summary>
    [MaxLength(200)]
    public string baiwang_invoice_pk { get; set; }
    /// <summary>
    /// 运输顺序
    /// </summary>
    public int transport_sequence { get; set; }
    /// <summary>
    /// 起运地
    /// </summary>
    [MaxLength(200)]
    public string transport_departure { get; set; }
    /// <summary>
    /// 到达地
    /// </summary>
    [MaxLength(200)]
    public string transport_arrive { get; set; }
    /// <summary>
    /// 运输工具种类
    /// </summary>
    [MaxLength(200)]
    public string transport_tool_type { get; set; }
    /// <summary>
    /// 运输工具牌号
    /// </summary>
    [MaxLength(200)]
    public string transport_tool_num { get; set; }
    /// <summary>
    /// 运输货物名称
    /// </summary>
    [MaxLength(500)]
    public string transport_goods_name { get; set; }
    /// <summary>
    /// 逻辑删除标记，0 正常、1 已删除
    /// 1 = 取消
    /// </summary>
    public int is_cancelled { get; set; }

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
