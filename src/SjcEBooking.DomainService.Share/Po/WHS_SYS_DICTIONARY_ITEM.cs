using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_SYS_DICTIONARY_ITEM : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }
    /// <summary>
    /// 关联字典类型
    /// </summary>
    [MaxLength(200)]
    public string dict_type_pk { get; set; }
    /// <summary>
    /// 稳定业务编码
    /// </summary>
    [MaxLength(200)]
    public string item_code { get; set; }
    /// <summary>
    /// 默认显示名称
    /// </summary>
    [MaxLength(200)]
    public string item_name { get; set; }
    /// <summary>
    /// 英文名称
    /// </summary>
    [MaxLength(200)]
    public string item_name_en { get; set; }
    /// <summary>
    /// 本地化名称
    /// </summary>
    [MaxLength(200)]
    public string item_name_local { get; set; }
    /// <summary>
    /// 简称
    /// </summary>
    [MaxLength(200)]
    public string short_name { get; set; }
    /// <summary>
    /// 详细说明
    /// </summary>
    [MaxLength(1000)]
    public string description { get; set; }
    /// <summary>
    /// 可选的父级节点
    /// </summary>
    [MaxLength(200)]
    public string parent_item_pk { get; set; }
    /// <summary>
    /// 排序
    /// </summary>
    public int sort_order { get; set; }
    /// <summary>
    /// 是否启用
    /// 1 = 启用
    /// </summary>
    public int is_active { get; set; }
    /// <summary>
    /// 是否系统内置
    /// </summary>
    public int is_system { get; set; }
    /// <summary>
    /// 是否默认选项
    /// </summary>
    public int is_default { get; set; }
    /// <summary>
    /// 是否允许编辑
    /// </summary>
    public int is_editable { get; set; }
    /// <summary>
    /// 是否允许删除
    /// </summary>
    public int is_deletable { get; set; }
    /// <summary>
    /// 是否允许用户选择
    /// </summary>
    public int is_selectable { get; set; }
    /// <summary>
    /// 适用模块
    /// </summary>
    [MaxLength(200)]
    public string applicable_module { get; set; }
    /// <summary>
    /// 适用贸易类型
    /// </summary>
    [MaxLength(200)]
    public string applicable_trade_type { get; set; }
    /// <summary>
    /// 可选仓库范围
    /// </summary>
    [MaxLength(200)]
    public string warehouse_pk { get; set; }
    /// <summary>
    /// 可选组织范围
    /// </summary>
    [MaxLength(200)]
    public string org_header_pk { get; set; }
    /// <summary>
    /// 生效时间
    /// </summary>
    [MaxLength(200)]
    public string effective_from { get; set; }
    /// <summary>
    /// 失效时间
    /// </summary>
    [MaxLength(200)]
    public string effective_to { get; set; }
    /// <summary>
    /// 外部系统编码
    /// </summary>
    [MaxLength(200)]
    public string external_system_code { get; set; }
    /// <summary>
    /// 外部系统名称
    /// </summary>
    [MaxLength(200)]
    public string external_system_name { get; set; }
    /// <summary>
    /// 扩展属性 JSON
    /// </summary>
    [Column(TypeName = "ntext")]
    public string extra_json { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    [MaxLength(1000)]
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
