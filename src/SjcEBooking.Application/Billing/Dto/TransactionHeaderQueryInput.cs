using SjcEBooking.Application.Common.Dto;

namespace SjcEBooking.Application.Billing.Dto
{
    /// <summary>
    /// Transaction Header 分页查询输入 DTO
    /// </summary>
    public class TransactionHeaderQueryInput : QueryPageInput
    {
        /// <summary>
        /// 账本类型: AR(应收) / AP(应付)
        /// </summary>
        public string ledger { get; set; }

        /// <summary>
        /// 发票日期起（含）
        /// </summary>
        public string invoiceDateFrom { get; set; }

        /// <summary>
        /// 发票日期止（含）
        /// </summary>
        public string invoiceDateTo { get; set; }
    }
}
