using Facade;
using SjcEBooking.DomainService.Share;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Booking
{
    /// <summary>
    /// 调用 Freight 系统的 eBooking JSON 导入接口。
    /// </summary>
    public class FreightBookingImportClient
    {
        private readonly HttpClient _httpClient;
        private readonly IFacadeConfiguration _configuration;

        public FreightBookingImportClient(HttpClient httpClient, IFacadeConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<JsonElement> ImportAsync(object payload, string expectedStatus = null)
        {
            if (string.IsNullOrWhiteSpace(_configuration.FreightImportEdiJsonUrl))
            {
                throw new AppException("FreightImportEdiJsonUrl is not configured.");
            }

            using var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");
            using var response = await _httpClient.PostAsync(_configuration.FreightImportEdiJsonUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();
            response.EnsureSuccessStatusCode();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            if (!result.TryGetProperty("success", out var success) || success.ValueKind != JsonValueKind.True)
            {
                var message = result.TryGetProperty("msg", out var msg) && msg.ValueKind == JsonValueKind.String
                    ? msg.GetString() : "Freight eBooking import failed.";
                throw new AppException(message);
            }
            if (!result.TryGetProperty("data", out var data)
                || data.ValueKind != JsonValueKind.Object
                || !data.TryGetProperty("ebookings", out var bookings)
                || bookings.ValueKind != JsonValueKind.Array || bookings.GetArrayLength() == 0)
            {
                throw new AppException("Freight import did not acknowledge the eBooking.");
            }
            foreach (var booking in bookings.EnumerateArray())
            {
                if (!booking.TryGetProperty("success", out var accepted) || accepted.ValueKind != JsonValueKind.True)
                {
                    throw new AppException("Freight eBooking import failed.");
                }
                if (expectedStatus != null && (!booking.TryGetProperty("bkg_status", out var status)
                    || status.ValueKind != JsonValueKind.String || status.GetString() != expectedStatus))
                {
                    throw new AppException("Freight did not confirm completion of the SI submission.");
                }
            }
            return result;
        }
    }
}
