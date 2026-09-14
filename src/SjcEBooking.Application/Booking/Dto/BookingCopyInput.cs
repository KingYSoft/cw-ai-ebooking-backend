namespace SjcEBooking.Application.Booking.Dto
{
    /// <summary>
    /// 以现有 eBooking 建立副本的输入。
    /// </summary>
    public class BookingCopyInput
    {
        /// <summary>
        /// 来源 eBooking 的 GUID 主键。
        /// </summary>
        public string pk { get; set; }
    }
}
