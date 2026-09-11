using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Booking.Dto
{
    /// <summary>
    /// Freight eBooking 提交输入。
    /// </summary>
    public class BookingSubmitInput : EntityDto<long>
    {
        /// <summary>
        /// eBooking 主键。
        /// </summary>
        public string pk { get; set; }

        /// <summary>
        /// 用于提交时查询组织信息，不保存到 eBooking。
        /// </summary>
        public string branch_pk { get; set; }
    }
}
