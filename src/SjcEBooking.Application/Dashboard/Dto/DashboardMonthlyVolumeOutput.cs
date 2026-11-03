using System.Collections.Generic;

namespace SjcEBooking.Application.Dashboard.Dto
{
    /// <summary>
    /// Dashboard 月度 Booking 量统计结果。
    /// </summary>
    public class DashboardMonthlyVolumeOutput
    {
        /// <summary>
        /// 统计结束年份。
        /// </summary>
        public int year { get; set; }

        /// <summary>
        /// 统计月份数量。
        /// </summary>
        public int months { get; set; }

        /// <summary>
        /// 月度 Booking/TEU/CBM 明细。
        /// </summary>
        public List<DashboardMonthlyVolumeItemOutput> items { get; set; } = new();

        /// <summary>
        /// TEU 最高的月份，使用 yyyy-MM 格式。
        /// </summary>
        public string peak_month { get; set; }

        /// <summary>
        /// 单月最高 TEU。
        /// </summary>
        public decimal peak_teu { get; set; }

        /// <summary>
        /// 统计月份的平均 TEU。
        /// </summary>
        public decimal average_monthly_teu { get; set; }

        /// <summary>
        /// 统计月份的 Booking 总数。
        /// </summary>
        public int total_booking_count { get; set; }

        /// <summary>
        /// 统计月份的 CBM 总量。
        /// </summary>
        public decimal total_volume_cbm { get; set; }

        /// <summary>
        /// 当前年份年初至今的 TEU 总量。
        /// </summary>
        public decimal total_ytd_teu { get; set; }

        /// <summary>
        /// 当前年份年初至今的 CBM 总量。
        /// </summary>
        public decimal total_ytd_volume_cbm { get; set; }
    }

    /// <summary>
    /// Dashboard 单月 Booking 量。
    /// </summary>
    public class DashboardMonthlyVolumeItemOutput
    {
        /// <summary>
        /// 月份，使用 yyyy-MM 格式。
        /// </summary>
        public string month { get; set; }

        /// <summary>
        /// 月份显示名称，使用 yyyy-MM 格式，便于前端本地化转换。
        /// </summary>
        public string month_label { get; set; }

        /// <summary>
        /// 当月有效 Booking 数量。
        /// </summary>
        public int booking_count { get; set; }

        /// <summary>
        /// 按集装箱类型配置汇总的 TEU。
        /// </summary>
        public decimal teu { get; set; }

        /// <summary>
        /// Booking 货物体积总量，单位为 CBM。
        /// </summary>
        public decimal cbm { get; set; }
    }
}
