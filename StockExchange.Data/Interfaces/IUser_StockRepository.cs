using StockExchange.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Data.Interfaces
{
    public interface IUser_StockRepository
    {
        Task AddStockAsync(User_StockEntity userStock);
        Task SellStockAsync(User_StockEntity userStock);
        Task<List<User_StockEntity>> GetByUserIdAndStatusAsync(int userId, StockStatus status);
    }
}
