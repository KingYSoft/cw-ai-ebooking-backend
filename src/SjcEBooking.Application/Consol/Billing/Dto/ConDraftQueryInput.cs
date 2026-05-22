using SjcEBooking.Application.Common.Dto;

namespace SjcEBooking.Application.Consol.Billing.Dto
{
    /// <summary>
    /// Consol 草稿箱分页查询输入 DTO
    /// </summary>
    public class ConDraftQueryInput : QueryPageInput
    {
        /// <summary>
        /// Consol PK
        /// </summary>
        public string conPk { get; set; }

        /// <summary>
        /// 费用类型: AP / AR
        /// </summary>
        public string chargeType { get; set; }
    }
}
