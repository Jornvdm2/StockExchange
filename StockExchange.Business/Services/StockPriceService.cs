using Microsoft.Extensions.Logging;
using StockExchange.Business.Domain;
using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;

namespace StockExchange.Business.Services
{
    public class StockPriceService : IStockPriceService
    {
        private readonly IStockPriceRepository _stockPriceRepository;
        private readonly IAlphaVantageClient _alphaVantageClient;
        private readonly ILogger<StockPriceService> _logger;

        public StockPriceService(
            IStockPriceRepository stockPriceRepository,
            IAlphaVantageClient alphaVantageClient,
            ILogger<StockPriceService> logger)
        {
            _stockPriceRepository = stockPriceRepository;
            _alphaVantageClient = alphaVantageClient;
            _logger = logger;
        }

        public async Task<StockPrice> GetLatestPriceAsync(int stockId)
        {
            var currentTime = DateTime.Now;
            return await _stockPriceRepository.GetLatestPriceForStockAsync(stockId, currentTime);
        }

        public async Task DeleteStockPricesAsync(int stockId)
        {
            await _stockPriceRepository.DeleteStockPricesAsync(stockId);
        }

        public async Task<List<StockPrice>> GetHistoricalPricesAsync(int stockId, string range)
        {
            return await _stockPriceRepository.GetStockPriceDataForRangeAsync(stockId, range);
        }

        public async Task SaveTimeSeriesAsync(string symbol, int stockId, string interval)
        {
            try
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
                    default:
                        _logger.LogWarning("Unknown interval '{Interval}' for symbol {Symbol}", interval, symbol);
                        return;
                }

                if (timeSeries == null || !timeSeries.Any())
                {
                    _logger.LogWarning("No time series data retrieved for symbol {Symbol} with interval {Interval}", symbol, interval);
                    return;
                }

                foreach (var entry in timeSeries)
                {
                    try
                    {
                        if (!DateTime.TryParse(entry.Key, out var date))
                        {
                            _logger.LogWarning("Failed to parse timestamp '{Key}' for symbol {Symbol}", entry.Key, symbol);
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
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to save stock price data for symbol {Symbol} at timestamp {Timestamp}", symbol, entry.Key);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving time series data for symbol {Symbol} with interval {Interval}", symbol, interval);
                throw;
            }
        }

    }
}
