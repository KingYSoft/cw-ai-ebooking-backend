using System;

namespace SjcEBooking.Application.Billing.Dto
{
    /// <summary>
    /// 根据发票日期查询汇率 输入 DTO
    /// </summary>
    public class QueryExchangeRateInput
    {
        /// <summary>
        /// 汇率起始期（对应 exrate_from）
        /// </summary>
        public string ExrateFrom { get; set; }

        /// <summary>
        /// 汇率截止期（对应 exrate_to）
        /// </summary>
        public string ExrateTo { get; set; }

        /// <summary>
        /// 发票日期
        /// </summary>
        public DateTime InvoiceDate { get; set; }
    }
}
