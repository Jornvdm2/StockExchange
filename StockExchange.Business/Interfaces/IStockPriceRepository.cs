using StockExchange.Business.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Interfaces
{
    public interface IStockPriceRepository
    {
        Task AddStockPriceAsync(StockPrice price);
        Task<StockPrice> GetLatestPriceForStockAsync(int stockId, DateTime currentTime);
        Task<List<StockPrice>> GetStockPriceDataForRangeAsync(int stockId, string range);
        Task DeleteStockPricesAsync(int stockId);
    }
}
