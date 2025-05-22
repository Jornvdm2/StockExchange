using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using System.Threading.Tasks;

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
            var entity = new TransactionEntity
            {
                UserId = transaction.UserId,
                StockId = transaction.StockId,
                TransactionType = transaction.TransactionType,
                Quantity = transaction.Quantity,
                Price = transaction.Price,
                TransactionDate = transaction.TransactionDate
            };

            await _transactionRepository.AddTransactionAsync(entity);
        }

        public async Task<List<Transaction>> GetTransactionsForUserStockAsync(int userId, int stockId)
        {
            var entities = await _transactionRepository.GetTransactionsForUserStockAsync(userId, stockId);

            return entities.Select(e => new Transaction
            {
                Id = e.Id,
                UserId = e.UserId,
                StockId = e.StockId,
                TransactionType = e.TransactionType,
                Quantity = e.Quantity,
                Price = e.Price,
                TransactionDate = e.TransactionDate
            }).ToList();
        }

    }
}

