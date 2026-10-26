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
  /// 与 sys_dept 多对多关系
  /// </summary>
  public class WHS_WAREHOUSE_DEPT : CreationAuditedEntity<long>, IPk
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }
    [MaxLength(200)]
    public string warehouse_pk { get; set; }
    [MaxLength(200)]
    public string dept_pk { get; set; }
  }
}
