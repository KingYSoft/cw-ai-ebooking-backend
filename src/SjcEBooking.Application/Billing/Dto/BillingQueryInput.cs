using SjcEBooking.Application.Common.Dto;

namespace SjcEBooking.Application.Billing.Dto
{
    /// <summary>
    /// Billing 分页查询输入 DTO
    /// </summary>
    public class BillingQueryInput : QueryPageInput
    {
        /// <summary>
        /// Shipment PK
        /// </summary>
        public string shpPk { get; set; }

        /// <summary>
        /// 费用类型: AP(应付) / AR(应收)
        /// </summary>
        public string chargeType { get; set; }
    }
}
