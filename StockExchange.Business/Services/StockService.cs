using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace StockExchange.Business.Services
{
    public class StockService : IStockService
    {
        private readonly AlphaVantageClient _alphaVantageClient;
        private readonly IStockRepository _stockRepository;
        private readonly IStockPriceRepository _stockPriceRepository;

        public StockService(
            AlphaVantageClient alphaVantageClient,
            IStockRepository stockRepository,
            IStockPriceRepository stockPriceRepository)
        {
            _alphaVantageClient = alphaVantageClient;
            _stockRepository = stockRepository;
            _stockPriceRepository = stockPriceRepository;
        }

        public async Task SaveStockDataAsync(string symbol)
        {
            var apiResponse = await _alphaVantageClient.GetDailyStockDataAsync(symbol);
            if (apiResponse?.TimeSeries == null || !apiResponse.TimeSeries.Any())
                throw new Exception("No data received from Alpha Vantage");

            var stock = await _stockRepository.GetStockByTickerAsync(symbol);
            if (stock == null)
            {
                stock = new StockEntity
                {
                    Ticker = symbol,
                    Name = symbol // You can change this if you fetch the full name elsewhere
                };
                await _stockRepository.AddStockAsync(stock);
            }

            foreach (var entry in apiResponse.TimeSeries)
            {
                // Key is in format "yyyy-MM-dd"
                if (!DateTime.TryParseExact(entry.Key, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                    continue;

                var priceEntity = new StockPriceEntity
                {
                    StockId = stock.Id,
                    Price = entry.Value.Close,
                    Timestamp = date
                };

                await _stockPriceRepository.AddStockPriceAsync(priceEntity);
            }
        }
    }
}


