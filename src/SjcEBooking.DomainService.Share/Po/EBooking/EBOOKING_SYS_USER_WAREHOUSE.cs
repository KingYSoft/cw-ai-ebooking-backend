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
  /// ebooking user 关联 warehouse
  /// </summary>
  public class EBOOKING_SYS_USER_WAREHOUSE : AuditedEntity<long>, IPk
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string user_pk { get; set; }

    [MaxLength(200)]
    public string warehouse_pk { get; set; }
  }
}
