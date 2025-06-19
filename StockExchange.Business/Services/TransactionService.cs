using Microsoft.Extensions.Logging;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;

namespace StockExchange.Business.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;

        public TransactionService(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task RecordTransactionAsync(Transaction transaction)
        {
            await _transactionRepository.AddTransactionAsync(transaction);
        }

        public async Task<List<Transaction>> GetTransactionsForUserStockAsync(int userId, int stockId)
        {
            return await _transactionRepository.GetTransactionsForUserStockAsync(userId, stockId);
        }
    }
}

