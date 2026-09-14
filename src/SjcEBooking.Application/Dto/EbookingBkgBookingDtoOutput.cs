using System;

namespace SjcEBooking.Application.Po.Dto
{
    public partial class EbookingBkgBookingDtoOutput
    {
        /// <summary>
        /// Booking 创建时间，用于 Dashboard 最新交易的日期展示。
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
