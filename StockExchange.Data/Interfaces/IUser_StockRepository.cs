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
        Task UpdateStockAsync(User_StockEntity userStock, bool isAdding);
        Task<List<User_StockEntity>> GetByUserIdAndStatusAsync(int userId, StockStatus status);
        Task DeleteStockAsync(int userId, int stockId);
        Task<User_StockEntity?> GetByUserIdAndStockIdAsync(int userId, int stockId);
    }
}
