using StockExchange.Business.Domain;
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
        private readonly IAlphaVantageClient _alphaVantageClient;
        private readonly IStockRepository _stockRepository;
        private readonly IStockPriceRepository _stockPriceRepository;

        public StockService(
            IAlphaVantageClient alphaVantageClient,
            IStockRepository stockRepository,
            IStockPriceRepository stockPriceRepository)
        {
            _alphaVantageClient = alphaVantageClient;
            _stockRepository = stockRepository;
            _stockPriceRepository = stockPriceRepository;
        }

        public async Task SaveStockDataAsync(string symbol)
        {
            var stock = await _stockRepository.GetStockByTickerAsync(symbol);
            if (stock == null)
            {
                var companyName = await _alphaVantageClient.GetCompanyNameAsync(symbol);
                stock = new StockEntity
                {
                    Ticker = symbol,
                    Name = companyName
                };
                await _stockRepository.AddStockAsync(stock);
            }

            await SaveTimeSeriesAsync(symbol, stock.Id, "daily");
            await SaveTimeSeriesAsync(symbol, stock.Id, "weekly");
            await SaveTimeSeriesAsync(symbol, stock.Id, "5min");
        }

        public async Task SaveTimeSeriesAsync(string symbol, int stockId, string interval)
        {
            Dictionary<string, StockPriceData> timeSeries = null;

            switch (interval)
            {
                case "daily":
                    var daily = await _alphaVantageClient.GetDailyStockDataAsync(symbol);
                    timeSeries = daily?.TimeSeriesDaily;
                    break;
                case "weekly":
                    var weekly = await _alphaVantageClient.GetWeeklyStockDataAsync(symbol);
                    timeSeries = weekly?.TimeSeriesWeekly;
                    break;
                case "5min":
                    var intraday = await _alphaVantageClient.GetIntradayStockDataAsync(symbol);
                    timeSeries = intraday?.TimeSeries5Min;
                    break;
            }

            if (timeSeries == null || !timeSeries.Any())
                return;

            foreach (var entry in timeSeries)
            {
                if (!DateTime.TryParse(entry.Key, out var date))
                    continue;

                var priceEntity = new StockPriceEntity
                {
                    StockId = stockId,
                    Timestamp = date,
                    Open = entry.Value.Open,
                    High = entry.Value.High,
                    Low = entry.Value.Low,
                    Close = entry.Value.Close,
                    Volume = entry.Value.Volume,
                    Interval = interval
                };

                await _stockPriceRepository.AddStockPriceAsync(priceEntity);
            }
        }
        public async Task<IEnumerable<Stock>> SearchStocksAsync(string query)
        {
            var stockEntities = await _stockRepository.SearchStocksAsync(query);

            var stocks = stockEntities.Select(entity => new Stock
            {
                Id = entity.Id,
                Name = entity.Name,
                Ticker = entity.Ticker
            });

            return stocks;
        }

        public async Task<Stock> GetStockByTickerAsync(string ticker)
        {
            var entity = await _stockRepository.GetStockByTickerAsync(ticker);
            if (entity == null) return null;

            return new Stock
            {
                Id = entity.Id,
                Name = entity.Name,
                Ticker = entity.Ticker
            };
        }
    }
}


