using Abp.Application.Services.Dto;
using SjcEBooking.Application.Po.Dto;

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

        public JobDocDataCreateUpdateDtoInput doc_data { get; set; }

    }
}
