
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class PO_HEAD : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// 1 = active
    /// </summary>
    [Comment("1 = active")]
    public int is_active { get; set; }

    [MaxLength(200)]
    public string po_number { get; set; } // 购订单号
    [MaxLength(200)]
    public string po_reference { get; set; } // 客户参考号
    [MaxLength(200)]
    public string po_date { get; set; } // 订单日期
    public int is_priority { get; set; }  // 是否优先订单
    public int is_released { get; set; } // BIT NOT NULL DEFAULT 0, -- 是否已释放

    [MaxLength(200)]
    public string status { get; set; }  // NOT NULL DEFAULT 'draft', -- 订单状态
    [MaxLength(200)]
    public string origin_name { get; set; }
    [MaxLength(200)]
    public string origin_code { get; set; }
    [MaxLength(200)]
    public string destination_name { get; set; }
    [MaxLength(200)]
    public string destination_code { get; set; }
    [MaxLength(200)]
    public string loading_name { get; set; }
    [MaxLength(200)]
    public string loading_code { get; set; }
    [MaxLength(200)]
    public string discharge_name { get; set; }
    [MaxLength(200)]
    public string discharge_code { get; set; }
    [MaxLength(200)]
    public string ex_required_date { get; set; }
    [MaxLength(200)]
    public string instore_date { get; set; }
    [MaxLength(200)]
    public string booking_confirm_date { get; set; }

    [MaxLength(200)]
    public string shipment_start { get; set; }
    [MaxLength(200)]
    public string shipment_end { get; set; }
    [MaxLength(200)]
    public string incoterm { get; set; }
    [MaxLength(200)]
    public string service_level { get; set; }
    [MaxLength(200)]
    public string transport_mode { get; set; }
    [MaxLength(200)]
    public string container_mode { get; set; }
    [MaxLength(200)]
    public string currency { get; set; }
    public int? outer_packs { get; set; }

    [MaxLength(200)]
    public string outer_packs_type { get; set; }

    [Precision(18, 5)]
    public decimal? total_weight { get; set; }

    [MaxLength(200)]
    public string weight_unit { get; set; }

    [Precision(18, 5)]
    public decimal? total_volume { get; set; }

    [MaxLength(200)]
    public string volume_unit { get; set; }
    [MaxLength(200)]
    public string buyer_name { get; set; }
    [MaxLength(200)]
    public string buyer_address1 { get; set; }
    [MaxLength(200)]
    public string buyer_address2 { get; set; }
    [MaxLength(200)]
    public string buyer_city { get; set; }
    [MaxLength(200)]
    public string buyer_state { get; set; }

    [MaxLength(200)]
    public string buyer_postal { get; set; }
    [MaxLength(200)]
    public string buyer_country_name { get; set; }
    [MaxLength(200)]
    public string buyer_country_code { get; set; }
    [MaxLength(200)]
    public string buyer_external_code { get; set; }
    [MaxLength(200)]
    public string seller_name { get; set; }
    [MaxLength(200)]
    public string seller_address1 { get; set; }
    [MaxLength(200)]
    public string seller_address2 { get; set; }
    [MaxLength(200)]
    public string seller_city { get; set; }
    [MaxLength(200)]
    public string seller_state { get; set; }
    [MaxLength(200)]
    public string seller_postal { get; set; }
    [MaxLength(200)]
    public string seller_country_name { get; set; }
    [MaxLength(200)]
    public string seller_country_code { get; set; }
    [MaxLength(200)]
    public string seller_external_code { get; set; }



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
