using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  /// <summary>
  /// 用户 table 表头 模版
  /// </summary>
  public class SYS_USER_HEADER_TEMPLATE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string user_pk { get; set; }
    /// <summary>
    /// 唯一，是哪个 table，MyUserSettingName Header 定义
    /// </summary>
    [MaxLength(200)]
    public string header_table_name { get; set; }
    /// <summary>
    /// 模版名称
    /// </summary>
    [MaxLength(200)]
    public string template_name { get; set; }
    [MaxLength(1000)]
    public string remarks { get; set; }
    /// <summary>
    /// 表头 json
    /// </summary>
    [Column(TypeName = "ntext")]
    public string header_json { get; set; }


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
