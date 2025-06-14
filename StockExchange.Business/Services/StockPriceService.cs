using StockExchange.Business.Domain;
using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Services
{
    public class StockPriceService : IStockPriceService
    {
        private readonly IStockPriceRepository _stockPriceRepository;
        private readonly IAlphaVantageClient _alphaVantageClient;

        public StockPriceService(IStockPriceRepository stockPriceRepository, IAlphaVantageClient alphaVantageClient)
        {
            _stockPriceRepository = stockPriceRepository;
            _alphaVantageClient = alphaVantageClient;
        }

        public async Task<StockPrice> GetLatestPriceAsync(int stockId)
        {
            var currentTime = DateTime.Now;
            var entity = await _stockPriceRepository.GetLatestPriceForStockAsync(stockId, currentTime);

            if (entity == null)
            {
                return null;
            }

            return new StockPrice
            {
                Id = entity.Id,
                StockId = entity.StockId,
                Timestamp = entity.Timestamp,
                Open = entity.Open,
                High = entity.High,
                Low = entity.Low,
                Close = entity.Close,
                Volume = entity.Volume,
                Interval = entity.Interval
            };
        }

        public async Task DeleteStockPricesAsync(int stockId)
        {
            await _stockPriceRepository.DeleteStockPricesAsync(stockId);
        }

        public async Task<List<StockPrice>> GetHistoricalPricesAsync(int stockId, string range)
        {
            var prices = await _stockPriceRepository.GetStockPriceDataForRangeAsync(stockId, range);
            {
                return prices;
            }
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
            {
                return;
            }

            foreach (var entry in timeSeries)
            {
                if (!DateTime.TryParse(entry.Key, out var date))
                {
                    continue;
                }

                var priceEntity = new StockPrice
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
    }
}
