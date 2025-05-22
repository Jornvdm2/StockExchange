using StockExchange.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Data.Interfaces
{
    public interface ITransactionRepository
    {
        Task AddTransactionAsync(TransactionEntity transaction);
        Task<List<TransactionEntity>> GetTransactionsForUserStockAsync(int userId, int stockId);
    }
}
