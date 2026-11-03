using System;
using System.Collections.Generic;

namespace SjcEBooking.Application.Po.Dto
{
    public partial class EbookingBkgBookingDtoOutput
    {
        /// <summary>
        /// Booking 创建时间，用于 Dashboard 最新交易的日期展示。
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Booking 的发货人名称，用于 Booking 列表展示。
        /// </summary>
        public string shipper_name { get; set; }

        /// <summary>
        /// Booking 的收货人名称，用于 Dashboard 最新交易展示。
        /// </summary>
        public string consignee_name { get; set; }

        /// <summary>
        /// 前端列表使用的业务状态名称。
        /// </summary>
        public string active_status { get; set; }

        /// <summary>
        /// 当前 Booking 是否允许保存编辑内容。
        /// </summary>
        public bool can_save { get; set; }

        /// <summary>
        /// 当前 Booking 是否允许提交；由 eBooking 与关联 SJC Booking 状态共同决定。
        /// </summary>
        public bool can_submit { get; set; }

        /// <summary>
        /// Booking 的集装箱信息，用于 Dashboard 最新交易展示。
        /// </summary>
        public List<EbookingBkgContainerSummaryDto> container_summary { get; set; } = new();

        /// <summary>
        /// Booking 列表的集装箱总数。
        /// </summary>
        public int? container_count { get; set; }

        /// <summary>
        /// Booking 列表的集装箱类型；多种类型使用逗号分隔。
        /// </summary>
        public string container_type { get; set; }

        /// <summary>
        /// Booking 关联 DocData 中的船名。
        /// </summary>
        public string vessel_name { get; set; }

        /// <summary>
        /// Booking 关联 DocData 中的航次。
        /// </summary>
        public string voyage_number { get; set; }
    }

    /// <summary>
    /// Dashboard 最新 Booking 的集装箱原始信息。
    /// </summary>
    public class EbookingBkgContainerSummaryDto
    {
        /// <summary>
        /// 集装箱类型，例如 20GP、40HC。
        /// </summary>
        public string pac_container_type { get; set; }

        /// <summary>
        /// 集装箱数量。
        /// </summary>
        public int? pac_container_count { get; set; }
    }
}
