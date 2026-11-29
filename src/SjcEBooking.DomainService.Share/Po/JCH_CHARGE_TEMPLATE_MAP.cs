using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class JCH_CHARGE_TEMPLATE_MAP : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// JCH_CHARGE_TEMPLATE pk
    /// </summary>
    [MaxLength(200)]
    public string template_pk { get; set; }

    [MaxLength(200)]
    public string company_pk { get; set; }
    [MaxLength(200)]
    public string branch_pk { get; set; }
    [MaxLength(200)]
    public string dept_pk { get; set; }
    /// <summary>
    /// 1 = 共享
    /// </summary>
    public int is_public { get; set; }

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
