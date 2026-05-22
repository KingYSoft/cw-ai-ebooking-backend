using SjcEBooking.Application.Common.Dto;

namespace SjcEBooking.Application.Consol.Billing.Dto
{
    /// <summary>
    /// Consol Billing 分页查询输入 DTO
    /// </summary>
    public class ConBillingQueryInput : QueryPageInput
    {
        /// <summary>
        /// Consol PK
        /// </summary>
        public string conPk { get; set; }

        /// <summary>
        /// 费用类型: AP(应付) / AR(应收)
        /// </summary>
        public string chargeType { get; set; }
    }
}
