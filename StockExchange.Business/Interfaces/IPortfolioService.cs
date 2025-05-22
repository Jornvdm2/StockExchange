using StockExchange.Business.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Interfaces
{
    public interface IPortfolioService
    {
        Task<Portfolio> GetPortfolioAsync(int userId);
        Task<bool> BuyStockAsync(int userId, string ticker, int quantity);
        Task SellStockAsync(int userId, string ticker, int amount);
        Task<Stock> GetStockWithOwnerAsync(int? userId, string ticker);
    }
}
