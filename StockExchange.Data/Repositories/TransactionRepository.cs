using StockExchange.Business.Domain;
using System.Text;
using MySql.Data.MySqlClient;
using System.Data;
using StockExchange.Business.Interfaces;
using Microsoft.Extensions.Logging;

namespace StockExchange.Data.Repositories
{
    public class TransactionRepository : DatabaseConfig, ITransactionRepository
    {
        private readonly ILogger<TransactionRepository> _logger;

        public TransactionRepository(string connectionString, ILogger<TransactionRepository> logger)
            : base(connectionString)
        {
            _logger = logger;
        }

        public async Task AddTransactionAsync(Transaction transaction)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string query = @"
                    INSERT INTO transaction 
                    (user_id, stock_id, transactionType, quantity, price, transactionDate) 
                    VALUES 
                    (@UserId, @StockId, @TransactionType, @Quantity, @Price, @TransactionDate)";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", transaction.UserId);
                cmd.Parameters.AddWithValue("@StockId", transaction.StockId);
                cmd.Parameters.AddWithValue("@TransactionType", transaction.TransactionType);
                cmd.Parameters.AddWithValue("@Quantity", transaction.Quantity);
                cmd.Parameters.AddWithValue("@Price", transaction.Price);
                cmd.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add transaction for user {UserId} and stock {StockId}", transaction.UserId, transaction.StockId);
                throw;
            }
        }

        public async Task<List<Transaction>> GetTransactionsForUserStockAsync(int userId, int stockId)
        {
            var transactions = new List<Transaction>();

            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string query = @"
                    SELECT * FROM transaction 
                    WHERE user_id = @UserId AND stock_id = @StockId 
                    ORDER BY transactionDate DESC";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@StockId", stockId);

                await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var transaction = new Transaction
                    {
                        Id = reader.GetInt32("id"),
                        UserId = reader.GetInt32("user_id"),
                        StockId = reader.GetInt32("stock_id"),
                        TransactionType = reader.GetString("transactionType"),
                        Quantity = reader.GetInt32("quantity"),
                        Price = reader.GetDecimal("price"),
                        TransactionDate = reader.GetDateTime("transactionDate")
                    };

                    transactions.Add(transaction);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve transactions for user {UserId} and stock {StockId}", userId, stockId);
                throw;
            }

            return transactions;
        }
    }
}
