namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingCancelInput
    {
        public long Id { get; set; }

        public string pk { get; set; }

        public string cancel_reason { get; set; }
    }
}
