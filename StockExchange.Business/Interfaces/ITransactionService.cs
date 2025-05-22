using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StockExchange.Business.Domain;

namespace StockExchange.Business.Interfaces
{
    public interface ITransactionService
    {
        Task RecordTransactionAsync(Transaction transaction);
        Task<List<Transaction>> GetTransactionsForUserStockAsync(int userId, int stockId);
    }
}
