using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_ORDER_SI_ITEM : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string whs_si_parent_table { get; set; }
    [MaxLength(200)]
    public string whs_si_parent_id { get; set; }
    [MaxLength(200)]
    public string whs_si_market { get; set; }
    [MaxLength(200)]
    public string whs_si_invoice_no { get; set; }
    [MaxLength(200)]
    public string whs_si_packing_list_no { get; set; }
    [MaxLength(200)]
    public string whs_si_item_no { get; set; }
    [MaxLength(200)]
    public string whs_si_item_desc { get; set; }
    public int? whs_si_package { get; set; }
    [Precision(18, 5)]
    public decimal? whs_si_pieces { get; set; }
    [Precision(18, 5)]
    public decimal? whs_si_gross_weight { get; set; }
    [Precision(18, 5)]
    public decimal? whs_si_net_weight { get; set; }
    [Precision(18, 5)]
    public decimal? whs_si_cbm { get; set; }
    public int whs_si_is_palletization { get; set; }
    public int whs_si_is_battery_included { get; set; }
    [MaxLength(200)]
    public string whs_si_hs_code { get; set; }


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
    public string whs_si_status { get; set; }
  }
}