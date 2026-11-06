using System.Threading.Tasks;
using SjcEBooking.Application.Booking.Dto;

namespace SjcEBooking.Application.Booking
{
    public interface IBookingApplication : ISjcEBookingApplicationBase
    {
        Task<BookingQueryPageOutput> QueryPage(BookingQueryPageInput input);

        Task<BookingDetailOutput> Detail(string pk);

        Task<BookingSaveOutput> Save(BookingSaveInput input);

        Task<BookingSaveOutput> Copy(BookingCopyInput input);

        Task<System.Collections.Generic.List<BookingStatusLogOutput>> QueryStatusLogs(string pk);

        Task<BookingSubmitOutput> Submit(BookingSubmitInput input);

        Task<BookingSubmitOutput> RequestModification(BookingRequestModificationInput input);

        Task<BookingSiSubmitOutput> SiSubmit(BookingSubmitInput input);

        Task<BookingSubmitOutput> Cancel(BookingCancelInput input);

        Task<BookingOcrNewBookingOutput> OcrNewBooking(string fileName, byte[] fileBytes, string contentType = null);
    }
}
