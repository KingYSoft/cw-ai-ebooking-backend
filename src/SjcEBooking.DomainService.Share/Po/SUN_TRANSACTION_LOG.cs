using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class SUN_TRANSACTION_LOG : CreationAuditedEntity<long>, IPk
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string sun_business_unit { get; set; }
    [MaxLength(200)]
    public string shipment_no { get; set; }
    [MaxLength(200)]
    public string transcation_no { get; set; }
    [MaxLength(200)]
    public string posting_header_id { get; set; }
    /// <summary>
    /// 1 = success
    /// </summary>
    [Comment("1 = success")]
    public int is_success { get; set; }
    [Column(TypeName = "ntext")]
    public string error_message { get; set; }
  }
}
