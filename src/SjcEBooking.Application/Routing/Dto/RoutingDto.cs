using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace SjcEBooking.Application.Routing.Dto
{
    /// <summary>
    /// Routing 分页查询输入
    /// </summary>
    public class RoutingQueryInput : PagedResultRequestDto
    {
        /// <summary>
        /// 业务主键（CON类型时为con_pk，SHP类型时为shipment_pk）
        /// </summary>
        public string bl_pk { get; set; }

        /// <summary>
        /// 父级类型（如 CON、SHP、BKG）
        /// </summary>
        public string parent_type { get; set; }
    }

    /// <summary>
    /// Routing 创建输入
    /// </summary>
    public class RoutingCreateInput
    {
        /// <summary>
        /// GUID PK
        /// </summary>
        [Required]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 1=active, 0=inactive
        /// </summary>
        public int routing_is_active { get; set; } = 1;

        /// <summary>
        /// 运输方式
        /// </summary>
        [MaxLength(200)]
        public string routing_transport_mode { get; set; }

        /// <summary>
        /// 航段顺序
        /// </summary>
        public int routing_leg_order { get; set; }

        /// <summary>
        /// 运输类型
        /// </summary>
        [MaxLength(200)]
        public string routing_transport_type { get; set; }

        /// <summary>
        /// 路由状态
        /// </summary>
        [MaxLength(200)]
        public string routing_status { get; set; }

        /// <summary>
        /// 船名
        /// </summary>
        [MaxLength(200)]
        public string routing_vessel { get; set; }

        /// <summary>
        /// 航次/航班号
        /// </summary>
        [MaxLength(200)]
        public string routing_voyage_flight { get; set; }

        /// <summary>
        /// 装货港
        /// </summary>
        [MaxLength(200)]
        public string routing_load_port { get; set; }

        /// <summary>
        /// 卸货港
        /// </summary>
        [MaxLength(200)]
        public string routing_discharge_port { get; set; }

        /// <summary>
        /// 预计出发时间
        /// </summary>
        [MaxLength(200)]
        public string routing_etd { get; set; }

        /// <summary>
        /// 实际出发时间
        /// </summary>
        [MaxLength(200)]
        public string routing_atd { get; set; }

        /// <summary>
        /// 预计到达时间
        /// </summary>
        [MaxLength(200)]
        public string routing_eta { get; set; }

        /// <summary>
        /// 实际到达时间
        /// </summary>
        [MaxLength(200)]
        public string routing_ata { get; set; }

        /// <summary>
        /// 承运商
        /// </summary>
        [MaxLength(200)]
        public string routing_carrier { get; set; }

        /// <summary>
        /// 父级类型（如 SHP、CON）
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string routing_parent_type { get; set; }

        /// <summary>
        /// 父级业务主键
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string routing_parent_pk { get; set; }
    }

    /// <summary>
    /// Routing 更新输入
    /// </summary>
    public class RoutingUpdateInput
    {
        /// <summary>
        /// 系统主键 ID
        /// </summary>
        [Required]
        public long Id { get; set; }

        /// <summary>
        /// 1=active, 0=inactive
        /// </summary>
        public int routing_is_active { get; set; }

        /// <summary>
        /// 运输方式
        /// </summary>
        [MaxLength(200)]
        public string routing_transport_mode { get; set; }

        /// <summary>
        /// 航段顺序
        /// </summary>
        public int routing_leg_order { get; set; }

        /// <summary>
        /// 运输类型
        /// </summary>
        [MaxLength(200)]
        public string routing_transport_type { get; set; }

        /// <summary>
        /// 路由状态
        /// </summary>
        [MaxLength(200)]
        public string routing_status { get; set; }

        /// <summary>
        /// 船名
        /// </summary>
        [MaxLength(200)]
        public string routing_vessel { get; set; }

        /// <summary>
        /// 航次/航班号
        /// </summary>
        [MaxLength(200)]
        public string routing_voyage_flight { get; set; }

        /// <summary>
        /// 装货港
        /// </summary>
        [MaxLength(200)]
        public string routing_load_port { get; set; }

        /// <summary>
        /// 卸货港
        /// </summary>
        [MaxLength(200)]
        public string routing_discharge_port { get; set; }

        /// <summary>
        /// 预计出发时间
        /// </summary>
        [MaxLength(200)]
        public string routing_etd { get; set; }

        /// <summary>
        /// 实际出发时间
        /// </summary>
        [MaxLength(200)]
        public string routing_atd { get; set; }

        /// <summary>
        /// 预计到达时间
        /// </summary>
        [MaxLength(200)]
        public string routing_eta { get; set; }

        /// <summary>
        /// 实际到达时间
        /// </summary>
        [MaxLength(200)]
        public string routing_ata { get; set; }

        /// <summary>
        /// 承运商
        /// </summary>
        [MaxLength(200)]
        public string routing_carrier { get; set; }
    }
}
