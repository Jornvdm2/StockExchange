using StockExchange.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Data.Interfaces
{
    public interface IStockPriceRepository
    {
        Task AddStockPriceAsync(StockPriceEntity price);
        Task<StockPriceEntity> GetLatestPriceForStockAsync(int stockId, DateTime currentTime);
    }
}
