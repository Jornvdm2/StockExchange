using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using StockExchange.Business.Interfaces;
namespace StockExchange.Business.ExternalApi
{
    public class AlphaVantageClient : IAlphaVantageClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl = "https://www.alphavantage.co/query";

        public AlphaVantageClient(HttpClient httpClient, string apiKey)
        {
            _httpClient = httpClient;
            _apiKey = apiKey;
        }

        public async Task<ApiResponse> GetDailyStockDataAsync(string symbol)
        {
            var url = $"{_baseUrl}?function=TIME_SERIES_DAILY&symbol={symbol}&apikey={_apiKey}";
            var response = await _httpClient.GetStringAsync(url);
            return JsonConvert.DeserializeObject<ApiResponse>(response);
        }

        public async Task<string> GetCompanyNameAsync(string symbol)
        {
            var url = $"{_baseUrl}?function=SYMBOL_SEARCH&keywords={symbol}&apikey={_apiKey}";
            var response = await _httpClient.GetStringAsync(url);
            var result = JsonConvert.DeserializeObject<JObject>(response);

            var bestMatch = result["bestMatches"]?.FirstOrDefault();
            return bestMatch?["2. name"]?.ToString() ?? symbol;
        }

        public async Task<ApiResponse> GetWeeklyStockDataAsync(string symbol)
        {
            var url = $"{_baseUrl}?function=TIME_SERIES_WEEKLY&symbol={symbol}&apikey={_apiKey}";
            var response = await _httpClient.GetStringAsync(url);
            return JsonConvert.DeserializeObject<ApiResponse>(response);
        }

        public async Task<ApiResponse> GetIntradayStockDataAsync(string symbol)
        {
            var url = $"{_baseUrl}?function=TIME_SERIES_INTRADAY&symbol={symbol}&interval=5min&apikey={_apiKey}&outputsize=full";
            var response = await _httpClient.GetStringAsync(url);
            return JsonConvert.DeserializeObject<ApiResponse>(response);
        }
    }

}
