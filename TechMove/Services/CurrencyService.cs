using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace TechMove.Services
{
    public class CurrencyService : ICurrencyService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const decimal FallbackRate = 18.45m;

        public CurrencyService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<decimal> GetLiveUsdToZarRateAsync()
        {
            // Using a reliable open-access public endpoint that requires no API keys for testing
            string url = "https://open.er-api.com/v6/latest/USD";

            try
            {
                var client = _httpClientFactory.CreateClient("CurrencyApiClient");
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    // Navigate through the standard JSON root matrix to find the ZAR exchange token
                    if (doc.RootElement.TryGetProperty("rates", out var rates) &&
                        rates.TryGetProperty("ZAR", out var zarRate))
                    {
                        return zarRate.GetDecimal();
                    }
                }
            }
            catch (Exception)
            {
                // Fall back gracefully to enterprise default configuration context if API is unreachable
                return FallbackRate;
            }

            return FallbackRate;
        }
    }
}