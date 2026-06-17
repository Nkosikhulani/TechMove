using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace TechMove.Services
{
    public interface ICurrencyExchangeService
    {
        Task<decimal> GetUsdToZarRateAsync();
    }

    public class CurrencyExchangeService : ICurrencyExchangeService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "UsdToZarRate";

        public CurrencyExchangeService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
        }

        public async Task<decimal> GetUsdToZarRateAsync()
        {
            // 1. Check if the rate is already in the cache
            if (_cache.TryGetValue(CacheKey, out decimal cachedRate))
            {
                return cachedRate;
            }

            try
            {
                string endpointUrl = "https://open.er-api.com/v6/latest/USD";
                var payloadString = await _httpClient.GetStringAsync(endpointUrl);

                using (JsonDocument jsonDoc = JsonDocument.Parse(payloadString))
                {
                    if (jsonDoc.RootElement.TryGetProperty("rates", out JsonElement rates) &&
                        rates.TryGetProperty("ZAR", out JsonElement zarValue))
                    {
                        decimal rate = zarValue.GetDecimal();

                        // 2. Cache the result for 1 hour
                        var cacheEntryOptions = new MemoryCacheEntryOptions()
                            .SetAbsoluteExpiration(TimeSpan.FromHours(1));

                        _cache.Set(CacheKey, rate, cacheEntryOptions);

                        return rate;
                    }
                }
            }
            catch (Exception)
            {
                // Fallback for API failure
                return 18.45m;
            }

            return 18.45m;
        }
    }
}