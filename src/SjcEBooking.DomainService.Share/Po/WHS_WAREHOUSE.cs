using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_WAREHOUSE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    [MaxLength(200)]
    public string warehouse_code { get; set; }

    [MaxLength(200)]
    public string warehouse_name { get; set; }
    [MaxLength(200)]
    public string short_name { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public int warehouse_type { get; set; }
    /// <summary>
    /// 国家二码
    /// </summary>
    [MaxLength(200)]
    public string country_code { get; set; }
    /// <summary>
    /// 省份
    /// </summary>
    [MaxLength(200)]
    public string province { get; set; }
    /// <summary>
    /// 城市
    /// </summary>
    [MaxLength(200)]
    public string city { get; set; }
    /// <summary>
    /// 区县
    /// </summary>
    [MaxLength(200)]
    public string district { get; set; }
    /// <summary>
    /// 详细门牌号地址
    /// </summary>
    [MaxLength(200)]
    public string detail_address { get; set; }
    /// <summary>
    /// 邮编
    /// </summary>
    [MaxLength(200)]
    public string zip_code { get; set; }
    /// <summary>
    /// 港口
    /// </summary>
    [MaxLength(200)]
    public string port_code { get; set; }
    /// <summary>
    /// 海关备案编码
    /// </summary>
    [MaxLength(200)]
    public string customs_code { get; set; }
    /// <summary>
    /// 海关备案名称
    /// </summary>
    [MaxLength(200)]
    public string customs_name { get; set; }
    /// <summary>
    /// 联系人
    /// </summary>
    [MaxLength(200)]
    public string contact_name { get; set; }
    /// <summary>
    /// 联系人电话
    /// </summary>
    [MaxLength(200)]
    public string contact_phone { get; set; }
    /// <summary>
    /// 联系人email
    /// </summary>
    [MaxLength(200)]
    public string contact_email { get; set; }


    [MaxLength(200)]
    public string create_user { get; set; }
    [DisableAuditing]
    [MaxLength(200)]
    public string last_modify_user { get; set; }
    [DisableAuditing]
    public new DateTime? LastModificationTime { get; set; }
    [DisableAuditing]
    public new long? LastModifierUserId { get; set; }

    [Column(TypeName = "ntext")]
    public string detail_address2 { get; set; }

  }
}
