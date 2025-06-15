using Microsoft.Extensions.Logging;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;

namespace StockExchange.Business.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILogger<TransactionService> _logger;

        public TransactionService(ITransactionRepository transactionRepository, ILogger<TransactionService> logger)
        {
            _transactionRepository = transactionRepository;
            _logger = logger;
        }

        public async Task RecordTransactionAsync(Transaction transaction)
        {
            try
            {
                var entity = new Transaction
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording transaction for user {UserId} and stock {StockId}",
                    transaction.UserId, transaction.StockId);
                throw new InvalidOperationException("Unable to record transaction at this time.", ex);
            }
        }

        public async Task<List<Transaction>> GetTransactionsForUserStockAsync(int userId, int stockId)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions for user {UserId} and stock {StockId}", userId, stockId);
                throw new InvalidOperationException("Unable to retrieve transactions at this time.", ex);
            }
        }
    }
}

