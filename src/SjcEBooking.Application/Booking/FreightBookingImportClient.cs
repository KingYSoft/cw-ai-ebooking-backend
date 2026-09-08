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

        public async Task<JsonElement> ImportAsync(object payload)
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
            return JsonSerializer.Deserialize<JsonElement>(responseBody);
        }
    }
}
