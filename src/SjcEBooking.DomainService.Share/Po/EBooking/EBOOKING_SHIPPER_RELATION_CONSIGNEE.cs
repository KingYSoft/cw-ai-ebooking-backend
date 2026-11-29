using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  /// <summary>
  /// shipper 关联 consignee
  /// </summary>
  public class EBOOKING_SHIPPER_RELATION_CONSIGNEE : Entity<long>, IPk
  {
    /// <summary>
    /// 务组 GUID，供成员、关联和用户绑定引用。
    /// </summary>
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// shipper org header pk
    /// </summary>
    [MaxLength(200)]
    public string shipper_org_header_pk { get; set; }

    /// <summary>
    /// consingee org header pk
    /// </summary>
    [MaxLength(200)]
    public string consignee_org_header_pk { get; set; }
  }
}
