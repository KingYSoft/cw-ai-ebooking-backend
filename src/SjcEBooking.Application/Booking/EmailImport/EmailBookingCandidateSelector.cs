using SjcEBooking.Application.Booking.Ocr;
namespace SjcEBooking.Application.Booking.EmailImport
{
    public sealed class EmailBookingCandidateSelector
    {
        public int? ExtractionId { get; private set; }
        public BookingOcrPayload Payload { get; private set; }

        public void Consider(int extractionId, string json)
        {
            if (ExtractionId.HasValue && extractionId <= ExtractionId.Value) return;
            if (!BookingOcrPayload.TryParse(json, out var payload)) return;
            ExtractionId = extractionId;
            Payload = payload;
        }
    }
}
