using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_DELIVERY_PORT : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }
    /// <summary>
    /// 关联 whs_delivery_dock
    /// </summary>
    [MaxLength(200)]
    public string delivery_dock_pk { get; set; }

    [MaxLength(200)]
    public string port_code { get; set; }
    [MaxLength(200)]
    public string port_name { get; set; }
    [MaxLength(200)]
    public string port_type { get; set; }
    [MaxLength(1000)]
    public string remarks { get; set; }
    /// <summary>
    /// 1 = active
    /// </summary>
    public int is_active { get; set; }
    // [MaxLength(200)]
    // public string branch_pk { get; set; }
    // [MaxLength(200)]
    // public string dept_pk { get; set; }
    // [MaxLength(200)]
    // public string company_pk { get; set; }
    [MaxLength(200)]
    public string warehouse_pk { get; set; }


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