using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class WHS_LOAD_PLAN : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// Load Plan No，系统生成或页面显示
        /// </summary>
        [MaxLength(200)]
        public string load_plan_no { get; set; }
        /// <summary>
        /// Mattel TP Number
        /// </summary>
        [MaxLength(200)]
        public string mattel_tp_number { get; set; }
        /// <summary>
        /// Outbound Job / 出库Job号
        /// </summary>
        [MaxLength(200)]
        public string outbound_job { get; set; }
        /// <summary>
        /// 船期计划周
        /// </summary>
        [MaxLength(200)]
        public string ship_plan_week { get; set; }
        /// <summary>
        /// 计划出库日期 / Outbound Date
        /// </summary>
        public DateTime? outbound_date { get; set; }
        /// <summary>
        /// Outbound SO
        /// </summary>
        [MaxLength(200)]
        public string outbound_so { get; set; }
        /// <summary>
        /// Market代码
        /// </summary>
        [MaxLength(200)]
        public string market { get; set; }
        /// <summary>
        /// Plant ID
        /// </summary>
        [MaxLength(200)]
        public string plant_id { get; set; }
        /// <summary>
        /// 运输方式
        /// </summary>
        [MaxLength(200)]
        public string shipping_mode { get; set; }
        /// <summary>
        /// 目的港
        /// </summary>
        [MaxLength(200)]
        public string port_of_discharge { get; set; }
        /// <summary>
        /// Market 对应最终目的地
        /// </summary>
        [MaxLength(200)]
        public string market_destination { get; set; }
        /// <summary>
        /// 船公司 / Carrier
        /// </summary>
        [MaxLength(200)]
        public string carrier { get; set; }
        /// <summary>
        /// 柜型，例如 20GP、40GP、40HQ
        /// </summary>
        [MaxLength(200)]
        public string container_size { get; set; }
        /// <summary>
        /// ABC标识
        /// </summary>
        [MaxLength(200)]
        public string abc_code { get; set; }
        /// <summary>
        /// Outbound B/L号
        /// </summary>
        [MaxLength(200)]
        public string outbound_bl { get; set; }
        /// <summary>
        /// 柜号 / Container Number
        /// </summary>
        [MaxLength(200)]
        public string container_number { get; set; }
        /// <summary>
        /// 封条号 / Seal Number
        /// </summary>
        [MaxLength(200)]
        public string seal_number { get; set; }
        /// <summary>
        /// 船名 / Vessel
        /// </summary>
        [MaxLength(200)]
        public string vessel { get; set; }
        /// <summary>
        /// 航次 / Voyage
        /// </summary>
        [MaxLength(200)]
        public string voyage { get; set; }
        /// <summary>
        /// 起运地 / Origin
        /// </summary>
        [MaxLength(200)]
        public string origin { get; set; }
        /// <summary>
        /// 起运港 / Port of Loading
        /// </summary>
        [MaxLength(200)]
        public string pol { get; set; }
        /// <summary>
        /// 预计开船日期 / ETD
        /// </summary>
        [MaxLength(200)]
        public string etd { get; set; }
        /// <summary>
        /// 卸货港 / Port of Discharge
        /// </summary>
        [MaxLength(200)]
        public string pod { get; set; }
        /// <summary>
        /// 最终目的地 / Final Destination
        /// </summary>
        [MaxLength(200)]
        public string final_destination { get; set; }
        /// <summary>
        /// 预计到港日期 / ETA
        /// </summary>
        [MaxLength(200)]
        public string eta { get; set; }
        /// <summary>
        /// SI截止时间
        /// </summary>
        [MaxLength(200)]
        public string si_cut_off { get; set; }
        /// <summary>
        /// VGM截止时间
        /// </summary>
        [MaxLength(200)]
        public string vgm_cut_off { get; set; }
        /// <summary>
        /// CY截止时间
        /// </summary>
        [MaxLength(200)]
        public string cy_cut_off { get; set; }
        /// <summary>
        /// 交货港 / Delivery Port
        /// </summary>
        [MaxLength(200)]
        public string delivery_port { get; set; }
        /// <summary>
        /// 货代 / Forwarder
        /// </summary>
        [MaxLength(200)]
        public string forwarder { get; set; }
        /// <summary>
        /// 工厂名称
        /// </summary>
        [MaxLength(200)]
        public string factory_name { get; set; }
        /// <summary>
        /// Load Plan 备注
        /// </summary>
        [Column(TypeName = "ntext")]
        public string remarks { get; set; }
        /// <summary>
        /// Draft / Confirmed / GeneratedOB / Cancelled
        /// </summary>
        [MaxLength(200)]
        public string status { get; set; }
        /// <summary>
        /// 生成后的 whs_outbound.pk
        /// </summary>
        [MaxLength(200)]
        public string generated_outbound_pk { get; set; }
        /// <summary>
        /// 生成后的 OB No / Outbound Job
        /// </summary>
        [MaxLength(200)]
        public string generated_outbound_no { get; set; }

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
        public string sys_load_plan_no { get; set; }
        [Precision(18, 5)]
        public decimal? tare_weight { get; set; }
        [MaxLength(200)]
        public string whs_market_pk { get; set; }
        [MaxLength(200)]
        public string whs_market { get; set; }

        [Column(TypeName = "ntext")]
        public string special_instruction { get; set; }
        /// <summary>
        /// mattel to number
        /// </summary>
        [MaxLength(200)]
        public string mattel_to_number { get; set; }
        [MaxLength(200)]
        public string carrier_so_number { get; set; }

        [MaxLength(200)]
        public string warehouse_pk { get; set; }
    }
}
