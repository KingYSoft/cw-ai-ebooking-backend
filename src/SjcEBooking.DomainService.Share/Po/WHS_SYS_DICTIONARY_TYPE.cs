using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_SYS_DICTIONARY_TYPE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// 字典类型编码
    /// </summary>
    [MaxLength(200)]
    public string dict_type_code { get; set; }
    /// <summary>
    /// 类型名称
    /// </summary>
    [MaxLength(200)]
    public string dict_type_name { get; set; }
    /// <summary>
    /// 所属模块
    /// </summary>
    [MaxLength(200)]
    public string module_code { get; set; }
    /// <summary>
    /// 说明
    /// </summary>
    [MaxLength(1000)]
    public string description { get; set; }
    /// <summary>
    /// 数据来源
    /// </summary>
    [MaxLength(200)]
    public string data_source { get; set; }
    /// <summary>
    /// 是否系统内置类型
    /// </summary>
    public int is_system { get; set; }
    /// <summary>
    /// 是否允许用户增加明细
    /// </summary>
    public int allow_custom_item { get; set; }
    /// <summary>
    /// 是否允许停用类型
    /// </summary>
    public int allow_disable { get; set; }
    /// <summary>
    /// 是否启用
    /// 1 = 启用
    /// </summary>
    public int is_active { get; set; }
    /// <summary>
    /// 可选的校验配置 JSON
    /// </summary>
    [Column(TypeName = "ntext")]
    public string validation_config { get; set; }
    /// <summary>
    /// 预留扩展 JSON
    /// </summary>
    [Column(TypeName = "ntext")]
    public string extra_json { get; set; }
    /// <summary>
    /// 排序
    /// </summary>
    public int sort_order { get; set; }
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
