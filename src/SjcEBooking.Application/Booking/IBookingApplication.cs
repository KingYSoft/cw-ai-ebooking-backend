using System.Threading.Tasks;
using SjcEBooking.Application.Booking.Dto;

namespace SjcEBooking.Application.Booking
{
    public interface IBookingApplication : ISjcEBookingApplicationBase
    {
        Task<BookingQueryPageOutput> QueryPage(BookingQueryPageInput input);

        Task<BookingDetailOutput> Detail(string pk);

        Task<BookingSaveOutput> Save(BookingSaveInput input);

        Task<BookingSubmitOutput> Submit(BookingSubmitInput input);

        Task<BookingSiSubmitOutput> SiSubmit(BookingSubmitInput input);

        Task<BookingSubmitOutput> Cancel(BookingCancelInput input);
    }
}
