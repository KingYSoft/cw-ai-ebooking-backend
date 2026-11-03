using System.Collections.Generic;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.Dashboard.Dto
{
    /// <summary>
    /// Dashboard 最近 Booking 查询结果。
    /// </summary>
    public class DashboardLatestBookingsOutput
    {
        /// <summary>
        /// 当前组织的有效 Booking 总数。
        /// </summary>
        public int total_count { get; set; }

        /// <summary>
        /// 按创建时间倒序返回的 Booking 数据。
        /// </summary>
        public List<EbookingBkgBookingDtoOutput> items { get; set; } = new();
    }
}
