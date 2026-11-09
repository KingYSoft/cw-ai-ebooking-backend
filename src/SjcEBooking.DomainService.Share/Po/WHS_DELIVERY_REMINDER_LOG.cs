using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_DELIVERY_REMINDER_LOG : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string config_pk { get; set; }
    [MaxLength(200)]
    public string reminder_type { get; set; }
    [MaxLength(200)]
    public string warehouse_pk { get; set; }
    [MaxLength(200)]
    public string warehouse_code { get; set; }
    public DateTime? report_date { get; set; }
    public DateTime? scheduled_send_date { get; set; }
    public DateTime? actual_send_time { get; set; }
    [Column(TypeName = "ntext")]
    public string recipient_emails { get; set; }
    [Column(TypeName = "ntext")]
    public string cc_emails { get; set; }
    [Column(TypeName = "ntext")]
    public string bcc_emails { get; set; }
    [MaxLength(1000)]
    public string email_subject { get; set; }
    [MaxLength(200)]
    public string trigger_type { get; set; }
    [MaxLength(200)]
    public string status { get; set; }
    public int retry_count { get; set; }
    [MaxLength(200)]
    public string parent_log_pk { get; set; }
    [Column(TypeName = "ntext")]
    public string error_message { get; set; }
    [MaxLength(1000)]
    public string skip_reason { get; set; }
    [MaxLength(1000)]
    public string attachment_name { get; set; }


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