using StockExchange.Data.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Data.Interfaces
{
    public interface IStockRepository
    {
        Task<StockEntity> GetStockByTickerAsync(string ticker);
        Task AddStockAsync(StockEntity stock);
        Task<List<StockEntity>> GetAllStocksAsync();
        Task<IEnumerable<StockEntity>> SearchStocksAsync(string query);
        Task<StockEntity> GetStockByIdAsync(int id);
    }

}

