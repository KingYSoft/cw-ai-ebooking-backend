using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_SO_RELEASE_HISTORY : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }
    /// <summary>
    /// 关联 WHS_ORDER.pk
    /// </summary>
    [MaxLength(200)]
    public string whs_order_pk { get; set; }
    /// <summary>
    /// 业务版本号，从 1 开始
    /// </summary>
    public int release_version { get; set; }
    /// <summary>
    /// 关联 WHS_E_DOCS.pk
    /// </summary>
    [MaxLength(200)]
    public string document_pk { get; set; }
    /// <summary>
    /// 正式 Release 时间
    /// </summary> 
    public DateTime? release_time { get; set; }
    /// <summary>
    /// Release 操作人
    /// </summary>
    [MaxLength(200)]
    public string release_by { get; set; }

    /// <summary>
    /// 
    /// </s是否当前最新版本ummary>
    public int is_latest { get; set; }

    /// <summary>
    /// 可选，修改原因
    /// </summary>
    [MaxLength(1000)]
    public string release_reason { get; set; }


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
