using StockExchange.Business.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Interfaces
{
    public interface IUser_StockRepository
    {
        Task UpdateStockAsync(UserStock userStock, bool isAdding);
        Task<List<UserStock>> GetByUserIdAndStatusAsync(int userId, StockStatus status);
        Task DeleteStockAsync(int userId, int stockId);
        Task<UserStock?> GetByUserIdAndStockIdAsync(int userId, int stockId);
    }
}
