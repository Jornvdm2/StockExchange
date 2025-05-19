using StockExchange.Business.ExternalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StockExchange.Business.Domain;

namespace StockExchange.Business.Interfaces
{
    public interface IStockService
    {
        Task SaveStockDataAsync(string symbol);
        Task SaveTimeSeriesAsync(string symbol, int stockId, string interval);
        Task<IEnumerable<Stock>> SearchStocksAsync(string query);
        Task<Stock> GetStockByTickerAsync(string ticker);
    }
}
