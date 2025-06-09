using StockExchange.Business.Domain;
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

        public StockPriceService(IStockPriceRepository stockPriceRepository)
        {
            _stockPriceRepository = stockPriceRepository;
        }

        public async Task<StockPrice> GetLatestPriceAsync(int stockId)
        {
            var currentTime = DateTime.Now;
            var entity = await _stockPriceRepository.GetLatestPriceForStockAsync(stockId, currentTime);

            if (entity == null)
                return null;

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

        public async Task<List<StockPrice>> GetHistoricalPricesAsync(int stockId, string range)
        {
            var prices = await _stockPriceRepository.GetStockPriceDataForRangeAsync(stockId, range);
            return prices;
        }
    }
}
