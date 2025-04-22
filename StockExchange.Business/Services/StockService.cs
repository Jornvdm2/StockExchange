using StockExchange.Business.Interfaces;
using StockExchange.Data.Entities;
using StockExchange.Data.Repositories;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Net.Http;
using StockExchange.Data.Interfaces;
using StockExchange.Data.Repositories;
using StockExchange.Business.ExternalApi;

namespace StockExchange.Business.Services
{
    public class StockService : IStockService
    {
        private readonly HttpClient _httpClient;
        private readonly IStockRepository _stockRepository;
        private readonly IStockPriceRepository _stockPriceRepository;

        public StockService(HttpClient httpClient, IStockRepository stockRepository, IStockPriceRepository stockPriceRepository)
        {
            _httpClient = httpClient;
            _stockRepository = stockRepository;
            _stockPriceRepository = stockPriceRepository;
        }

        public async Task SaveStockDataAsync(string symbol)
        {
            var url = $"https://www.alphavantage.co/query?function=TIME_SERIES_DAILY&symbol={symbol}&apikey=YOUR_API_KEY";
            var response = await _httpClient.GetStringAsync(url);

            var stockData = JsonConvert.DeserializeObject<ApiResponse>(response);

            var stock = await _stockRepository.GetStockByTickerAsync(symbol);
            if (stock == null)
            {
                stock = new StockEntity
                {
                    Ticker = symbol,
                    Name = "Stock Name"  
                };
                await _stockRepository.AddStockAsync(stock);
            }

            foreach (var priceData in stockData.TimeSeries)
            {
                var price = new StockPriceEntity
                {
                    StockId = stock.Id,
                    Price = priceData.Value.Close,  
                    Timestamp = priceData.Key
                };
                await _stockPriceRepository.AddStockPriceAsync(price);
            }
        }
    }
}

