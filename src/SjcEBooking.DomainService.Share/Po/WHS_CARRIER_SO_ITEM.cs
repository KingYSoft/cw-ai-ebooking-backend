using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_CARRIER_SO_ITEM : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [MaxLength(200)]
    public string carrier_so_pk { get; set; }
    /// <summary>
    /// 明细行号
    /// </summary>
    [MaxLength(200)]
    public string line_no { get; set; }

    /// <summary>
    /// Booking Reference
    /// </summary>
    [MaxLength(200)]
    public string booking_reference { get; set; }
    /// <summary>
    /// PO Number
    /// </summary> 
    [MaxLength(200)]
    public string po_number { get; set; }
    /// <summary>
    /// Item Number
    /// </summary>
    [MaxLength(200)]
    public string item_number { get; set; }
    /// <summary>
    /// -- Cargo Description
    /// </summary>
    [MaxLength(200)]
    public string cargo_description { get; set; }
    /// <summary>
    /// -- Commodity / Cargo Group
    /// </summary>
    [MaxLength(200)]
    public string commodity { get; set; }
    /// <summary>
    /// -- 数量 
    /// </summary> 
    [Precision(18, 5)]
    public decimal? quantity { get; set; }
    /// <summary>
    /// -- 数量单位
    /// </summary>
    [MaxLength(200)]
    public string uom { get; set; }
    /// <summary>
    /// -- 箱数
    /// </summary>
    [Precision(18, 5)]
    public decimal? carton_quantity { get; set; }
    /// <summary>
    /// -- 毛重 
    /// </summary>
    [Precision(18, 5)]
    public decimal? gross_weight { get; set; }
    /// <summary>
    /// -- 净重
    /// </summary>
    [Precision(18, 5)]
    public decimal? net_weight { get; set; }
    /// <summary>
    /// -- 重量单位，例如KG
    /// </summary>
    [MaxLength(200)]
    public string weight_uom { get; set; }
    /// <summary>
    /// -- CBM / Volume
    /// </summary>
    [Precision(18, 5)]
    public decimal? cbm { get; set; }
    /// <summary>
    /// -- 体积单位，例如CBM
    /// </summary>
    [MaxLength(200)]
    public string volume_uom { get; set; }
    /// <summary>
    /// -- 包装类型，例如CTN、PALLET
    /// </summary>
    [MaxLength(200)]
    public string package_type { get; set; }
    /// <summary>
    /// -- HS Code
    /// </summary>
    [MaxLength(200)]
    public string hs_code { get; set; }
    /// <summary>
    /// -- Invoice Number
    /// </summary>
    [MaxLength(200)]
    public string invoice_number { get; set; }
    /// <summary>
    /// -- Packing List Number
    /// </summary>
    [MaxLength(200)]
    public string packing_list_number { get; set; }
    /// <summary>
    /// -- Shipping Mark
    /// </summary>
    [MaxLength(200)]
    public string shipping_mark { get; set; }
    /// <summary>
    /// -- 工厂
    /// </summary>
    [MaxLength(200)]
    public string factory_name { get; set; }
    /// <summary>
    /// -- Market PK
    /// </summary>
    [MaxLength(200)]
    public string whs_market_pk { get; set; }
    /// <summary>
    /// -- Market
    /// </summary>
    [MaxLength(200)]
    public string whs_market { get; set; }
    /// <summary>
    /// -- 明细原始JSON
    /// </summary>
    [Column(TypeName = "ntext")]
    public string raw_json { get; set; }
    /// <summary>
    /// -- 明细备注
    /// </summary>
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

