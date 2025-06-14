using StockExchange.Business.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Interfaces
{
    public interface IStockPriceService
    {
        Task<StockPrice> GetLatestPriceAsync(int stockId);
        Task<List<StockPrice>> GetHistoricalPricesAsync(int stockId, string range);
        Task SaveTimeSeriesAsync(string symbol, int stockId, string interval);
        Task DeleteStockPricesAsync(int stockId);
    }
}
