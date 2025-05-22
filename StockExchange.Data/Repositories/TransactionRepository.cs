using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace StockExchange.Data.Repositories
{
    public class TransactionRepository : Database, ITransactionRepository
    {
        public TransactionRepository(string connectionString) : base(connectionString) { }

        public async Task AddTransactionAsync(TransactionEntity transaction)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"INSERT INTO transaction 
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
        }

        public async Task<List<TransactionEntity>> GetTransactionsForUserStockAsync(int userId, int stockId)
        {
            var transactions = new List<TransactionEntity>();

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
                    var transaction = new TransactionEntity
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
