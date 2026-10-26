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
  /// 市场表
  /// </summary>
  public class WHS_MARKET_PARTY : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }
    /// <summary>
    /// 1 = active
    /// </summary>
    public int is_active { get; set; }
    [MaxLength(200)]
    public string whs_market_pk { get; set; }
    [MaxLength(200)]
    public string party_type { get; set; }
    [MaxLength(200)]
    public string company_code { get; set; }
    [MaxLength(200)]
    public string company_name { get; set; }
    [MaxLength(1000)]
    public string address_line1 { get; set; }
    [MaxLength(1000)]
    public string address_line2 { get; set; }
    [MaxLength(200)]
    public string city { get; set; }
    [MaxLength(200)]
    public string state_province { get; set; }

    [MaxLength(200)]
    public string postal_code { get; set; }

    [MaxLength(200)]
    public string country { get; set; }

    [MaxLength(200)]
    public string country_code { get; set; }

    [Column(TypeName = "ntext")]
    public string full_address { get; set; }

    [MaxLength(200)]
    public string contact_name { get; set; }

    [MaxLength(200)]
    public string country_department { get; set; }

    [MaxLength(200)]
    public string telephone { get; set; }
    [MaxLength(200)]
    public string extension_no { get; set; }
    [MaxLength(200)]
    public string mobile { get; set; }
    [MaxLength(200)]
    public string fax { get; set; }
    [MaxLength(200)]
    public string email1 { get; set; }
    [MaxLength(200)]
    public string email2 { get; set; }
    /// <summary>
    /// 1 = same_as_consignee
    /// </summary>
    public int same_as_consignee { get; set; }

    [Column(TypeName = "ntext")]
    public string source_text { get; set; }
    [Column(TypeName = "ntext")]
    public string remarks { get; set; }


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
