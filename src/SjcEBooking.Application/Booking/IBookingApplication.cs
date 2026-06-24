// using System;
// using System.Threading.Tasks;
// using SjcEBooking.Application.Booking.Dto;

// namespace SjcEBooking.Application.Booking
// {
//     public interface IBookingApplication : ISjcEBookingApplicationBase
//     {
//         Task<BookingTblOutput> Tbl(BookingTblInput input);
//         Task<BookingQueryOrgAddressOutput> QueryOrgAddress(BookingQueryOrgAddressInput input);
//         Task<BookingSaveOutput> Save(BookingSaveInput input);
//         Task<BookingConvertToShipmentOutput> ConvertToShipment(BookingConvertToShipmentInput input);
//         Task<byte[]> Export(BookingTblInput input);
//         Task<BookingOcrNewBookingOutput> OcrNewBooking(string fileName, byte[] fileBytes);

//     }
// }
