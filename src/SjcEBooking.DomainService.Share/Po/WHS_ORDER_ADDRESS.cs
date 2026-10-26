using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_ORDER_ADDRESS : WHS_ORDER_ADDRESS_BASE
  {

  }
  public abstract class WHS_ORDER_ADDRESS_BASE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// whs_order
    /// </summary>
    [MaxLength(200)]
    public string wso_order_pk { get; set; }
    /// <summary>
    /// 1 = active
    /// </summary>
    public int wso_is_active { get; set; }
    /// <summary>
    /// 序列
    /// </summary>
    public string wso_sequence { get; set; }
    [MaxLength(200)]
    public string wso_address_type { get; set; }
    [MaxLength(200)]
    public string wso_source_address_pk { get; set; }
    [MaxLength(200)]
    public string wso_source_type { get; set; }
    [MaxLength(200)]
    public string wso_address_code { get; set; }
    [MaxLength(200)]
    public string wso_name { get; set; }
    [MaxLength(200)]
    public string wso_contact { get; set; }
    [MaxLength(200)]
    public string wso_attn { get; set; }
    [Column(TypeName = "ntext")]
    public string wso_address_desc { get; set; }
    [MaxLength(200)]
    public string wso_address1 { get; set; }
    [MaxLength(200)]
    public string wso_address2 { get; set; }
    [MaxLength(200)]
    public string wso_address3 { get; set; }
    [MaxLength(200)]
    public string wso_state { get; set; }
    [MaxLength(200)]
    public string wso_postal_code { get; set; }
    [MaxLength(200)]
    public string wso_country_code { get; set; }
    [MaxLength(200)]
    public string wso_tel { get; set; }
    [MaxLength(200)]
    public string wso_mobile { get; set; }
    [MaxLength(200)]
    public string wso_fax { get; set; }
    [MaxLength(200)]
    public string wso_email { get; set; }
    [MaxLength(200)]
    public string wso_ein_number { get; set; }
    [MaxLength(200)]
    public string wso_vat_number { get; set; }
    [MaxLength(200)]
    public string wso_usci { get; set; }
    [MaxLength(200)]
    public string wso_gov_reg_num { get; set; }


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
    public string factory_short_code { get; set; }
  }
}
