using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{

  /// <summary>
  /// 不用了
  /// </summary>
  [Obsolete]
  public class EBOOKING_PARTY_RELATION : CreationAuditedEntity<long>, IPk
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// 关联 EBOOKING_PARTY_ROLE pk
    /// </summary>
    [MaxLength(200)]
    public string role_relation_pk { get; set; }

    [MaxLength(200)]
    public string agent_org_header_pk { get; set; }
    [MaxLength(200)]
    public string consignee_org_header_pk { get; set; }
    [MaxLength(200)]
    public string shipper_org_header_pk { get; set; }
  }
}

