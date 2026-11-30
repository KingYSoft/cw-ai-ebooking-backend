using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_HOLIDAY : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string country_code { get; set; }
    [MaxLength(200)]
    public string warehouse_pk { get; set; }
    public DateTime? holiday_date { get; set; }
    [MaxLength(200)]
    public string holiday_name { get; set; }
    [MaxLength(200)]
    public string holiday_type { get; set; }
    [MaxLength(1000)]
    public string description { get; set; }
    public int is_active { get; set; }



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
