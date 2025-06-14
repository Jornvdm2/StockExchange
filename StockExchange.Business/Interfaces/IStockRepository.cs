using StockExchange.Business.Domain;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Interfaces
{
    public interface IStockRepository
    {
        Task<Stock> GetStockByTickerAsync(string ticker);
        Task AddStockAsync(Stock stock);
        Task<List<Stock>> SearchStocksAsync(string query);
        Task<Stock> GetStockByIdAsync(int id);
        Task<List<Stock>> GetAllStocksAsync();
        Task DeleteStockAsync(int stockId);
    }

}

