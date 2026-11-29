using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
  public class WHS_CARRIER_SO : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
  {
    [Comment("GUID PK")]
    [MaxLength(36)]
    public string pk { get; set; }

    /// <summary>
    /// Carrier SO Number
    /// </summary>
    [MaxLength(200)]
    public string carrier_so_number { get; set; }
    /// <summary>
    /// Booking Number
    /// </summary>
    [MaxLength(200)]
    public string booking_number { get; set; }
    /// <summary>
    /// Carrier / 船公司
    /// </summary>
    [MaxLength(200)]
    public string carrier { get; set; }
    /// <summary>
    /// 运输方式
    /// </summary>
    [MaxLength(200)]
    public string shipping_mode { get; set; }
    /// <summary>
    /// 柜号
    /// </summary>
    [MaxLength(200)]
    public string container_number { get; set; }
    /// <summary>
    /// 柜型，例如20GP、40GP、40HQ
    /// </summary>
    [MaxLength(200)]
    public string container_type { get; set; }
    /// <summary>
    /// 封条号
    /// </summary>
    [MaxLength(200)]
    public string seal_number { get; set; }
    /// <summary>
    /// 船名
    /// </summary>
    [MaxLength(200)]
    public string vessel { get; set; }
    /// <summary>
    /// 航次
    /// </summary>
    [MaxLength(200)]
    public string voyage { get; set; }
    /// <summary>
    /// 起运港 code
    /// </summary>
    [MaxLength(200)]
    public string port_of_load { get; set; }
    /// <summary>
    /// 起运港 name
    /// </summary>
    [MaxLength(200)]
    public string port_of_load_name { get; set; }
    /// <summary>
    /// 卸货港 code
    /// </summary>
    [MaxLength(200)]
    public string port_of_discharge { get; set; }
    /// <summary>
    /// 卸货港 name
    /// </summary>
    [MaxLength(200)]
    public string port_of_discharge_name { get; set; }
    /// <summary>
    /// 最终目的地 code
    /// </summary>
    [MaxLength(200)]
    public string final_destination { get; set; }
    /// <summary>
    /// 最终目的地 name
    /// </summary>
    [MaxLength(200)]
    public string final_destination_name { get; set; }
    /// <summary>
    /// 预计开船日期
    /// yyyy-MM-dd
    /// </summary>
    [MaxLength(200)]
    public string etd { get; set; }
    /// <summary>
    /// 预计到港日期
    /// yyyy-MM-dd
    /// </summary>
    [MaxLength(200)]
    public string eta { get; set; }
    /// <summary>
    /// CY截止时间
    /// yyyy-MM-dd
    /// </summary>
    [MaxLength(200)]
    public string cy_cut_off { get; set; }
    /// <summary>
    /// SI截止时间
    /// yyyy-MM-dd
    /// </summary>
    [MaxLength(200)]
    public string si_cut_off { get; set; }
    /// <summary>
    /// VGM截止时间
    /// yyyy-MM-dd
    /// </summary>
    [MaxLength(200)]
    public string vgm_cut_off { get; set; }
    /// <summary>
    /// Market PK
    /// </summary>
    [MaxLength(200)]
    public string whs_market_pk { get; set; }
    /// <summary>
    /// Market code
    /// </summary>
    [MaxLength(200)]
    public string whs_market { get; set; }
    /// <summary>
    /// 工厂名称
    /// </summary>
    [MaxLength(200)]
    public string factory_name { get; set; }
    /// <summary>
    /// 货代
    /// </summary>
    [MaxLength(200)]
    public string forwarder { get; set; }
    /// <summary>
    /// 状态：Draft / Imported / Confirmed / Cancelled
    /// </summary>
    [MaxLength(200)]
    public string status { get; set; }
    /// <summary>
    /// 原始导入文件名
    /// </summary>
    [MaxLength(500)]
    public string source_file_name { get; set; }
    /// <summary>
    ///  来源，例如Excel、PDF、API
    /// </summary>
    [MaxLength(200)]
    public string source_type { get; set; }
    /// <summary>
    /// 外部数据唯一标识
    /// </summary>
    [MaxLength(200)]
    public string external_reference { get; set; }
    /// <summary>
    /// 导入批次号
    /// </summary>
    [MaxLength(200)]
    public string import_batch_no { get; set; }
    /// <summary>
    /// 原始JSON报文
    /// </summary>
    [Column(TypeName = "ntext")]
    public string raw_json { get; set; }
    /// <summary>
    /// 备注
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

    [MaxLength(200)]
    public string b_l_number { get; set; }
    [MaxLength(200)]
    public string transport { get; set; }
    [MaxLength(200)]
    public string bol { get; set; }
    [MaxLength(200)]
    public string whs_plant_id { get; set; }
    [MaxLength(200)]
    public string doc_cut_off { get; set; }
    [MaxLength(200)]
    public string final_destination_eta { get; set; }
    [MaxLength(200)]
    public string so_confirm { get; set; }

    [MaxLength(200)]
    public string warehouse_pk { get; set; }

    public DateTime? laden_on_board_date { get; set; }
  }
}
