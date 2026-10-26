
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
  /// 
  /// </summary>
  public class WHS_ORDER_CONTAINER : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string whs_order_pk { get; set; }

    public int is_cancel { get; set; }

    [MaxLength(200)]
    public string container_type { get; set; }

    [MaxLength(200)]
    public string seal_number { get; set; }
    [MaxLength(200)]
    public string container_number { get; set; }
    /// <summary>
    /// count
    /// </summary>
    [Comment("count")]
    public int? count { get; set; }


    [MaxLength(200)]
    public string create_user { get; set; }
    [DisableAuditing]
    [MaxLength(200)]
    public string last_modify_user { get; set; }
    [DisableAuditing]
    public new DateTime? LastModificationTime { get; set; }
    [DisableAuditing]
    public new long? LastModifierUserId { get; set; }

    [MaxLength(200)]
    public string carrier_so_pk { get; set; }
  }
}
