using Microsoft.Extensions.Logging;
using Myapp.Core.Services.Interfaces;
using MyApp.Application.Services.Interfaces;
using MyApp.Dto.ExternalDtos;
using System.Net.Http;
using System.Net.Http.Json;

namespace Myapp.Infrastructure.ExternalServices
{
    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CurrencyService> _logger;

        public CurrencyService(HttpClient httpClient, ILogger<CurrencyService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IDictionary<string, decimal>> GetLatestRatesAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<CurrencyResponseDto>("latest");
                return response?.Data ?? new Dictionary<string, decimal>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Currency API failed");
                throw;
            }
        }
    }
}
