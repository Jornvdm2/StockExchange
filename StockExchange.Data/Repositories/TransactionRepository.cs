
using System;
using StockExchange.Business.Domain;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;

namespace StockExchange.Data.Repositories
{
    public class TransactionRepository : DatabaseConfig, ITransactionRepository
    {
        public TransactionRepository(string connectionString) : base(connectionString) { }

        public async Task AddTransactionAsync(Transaction transaction)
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

            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"INSERT INTO transaction 
                                (user_id, stock_id, transactionType, quantity, price, transactionDate) 
                                VALUES 
                                (@UserId, @StockId, @TransactionType, @Quantity, @Price, @TransactionDate)";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", entity.UserId);
                cmd.Parameters.AddWithValue("@StockId", entity.StockId);
                cmd.Parameters.AddWithValue("@TransactionType", entity.TransactionType);
                cmd.Parameters.AddWithValue("@Quantity", entity.Quantity);
                cmd.Parameters.AddWithValue("@Price", entity.Price);
                cmd.Parameters.AddWithValue("@TransactionDate", entity.TransactionDate);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<List<Transaction>> GetTransactionsForUserStockAsync(int userId, int stockId)
        {
            var transactions = new List<Transaction>();

            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"SELECT * FROM transaction 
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

            return transactions;
        }

    }
}
