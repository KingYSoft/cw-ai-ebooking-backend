using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_DELIVERY_REMINDER_CONFIG : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }
    [MaxLength(200)]
    public string config_code { get; set; }
    [MaxLength(200)]
    public string config_name { get; set; }
    [MaxLength(200)]
    public string reminder_type { get; set; }
    [MaxLength(200)]
    public string warehouse_pk { get; set; }
    [MaxLength(200)]
    public string country_code { get; set; }
    [MaxLength(200)]
    public string time_zone { get; set; }
    /// <summary>
    /// 发送时间
    /// </summary>
    public DateTime? send_time { get; set; }

    /// <summary>
    /// 允许发送星期
    /// </summary>
    [MaxLength(200)]
    public string send_days { get; set; }
    /// <summary>
    /// TO 收件人
    /// </summary>
    [Column(TypeName = "ntext")]
    public string recipient_emails { get; set; }
    [Column(TypeName = "ntext")]
    public string cc_emails { get; set; }
    [Column(TypeName = "ntext")]
    public string bcc_emails { get; set; }
    [MaxLength(1000)]
    public string email_subject { get; set; }
    /// <summary>
    /// 1=启用
    /// </summary>
    public int is_active { get; set; }
    public int max_retry_count { get; set; }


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
