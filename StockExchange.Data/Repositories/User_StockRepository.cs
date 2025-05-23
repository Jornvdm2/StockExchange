using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace StockExchange.Data.Repositories
{
    public class User_StockRepository : Database, IUser_StockRepository
    {
        public User_StockRepository(string connectionString) : base(connectionString) { }

        public async Task UpdateStockAsync(User_StockEntity userStock, bool isAdding)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"
        INSERT INTO user_stock (user_id, stock_id, stockStatus, stockAmount)
        VALUES (@UserId, @StockId, @StockStatus, @StockAmount)
        ON DUPLICATE KEY UPDATE
            stockAmount = stockAmount + @AmountChange,
            stockStatus = @StockStatus;";

                int amountChange = isAdding ? userStock.StockAmount ?? 0 : -(userStock.StockAmount ?? 0);

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userStock.UserId);
                cmd.Parameters.AddWithValue("@StockId", userStock.StockId);
                cmd.Parameters.AddWithValue("@StockStatus", (int)userStock.StockStatus);
                cmd.Parameters.AddWithValue("@StockAmount", userStock.StockAmount);
                cmd.Parameters.AddWithValue("@AmountChange", amountChange);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }



        public async Task<List<User_StockEntity>> GetByUserIdAndStatusAsync(int userId, StockStatus status)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"
                SELECT user_id, stock_id, stockStatus, stockAmount
                FROM user_stock
                WHERE user_id = @UserId AND stockStatus = @StockStatus;";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@StockStatus", (int)status);

                await conn.OpenAsync();
                var reader = await cmd.ExecuteReaderAsync();

                var userStocks = new List<User_StockEntity>();

                while (await reader.ReadAsync())
                {
                    var userStock = new User_StockEntity
                    {
                        UserId = reader.GetInt32("user_id"),
                        StockId = reader.GetInt32("stock_id"),
                        StockStatus = (StockStatus)reader.GetInt32("stockStatus"),
                        StockAmount = reader.IsDBNull(reader.GetOrdinal("stockAmount")) ? null : reader.GetInt32("stockAmount")
                    };

                    userStocks.Add(userStock);
                }

                return userStocks;
            }
        }
        public async Task DeleteStockAsync(int userId, int stockId)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "DELETE FROM user_stock WHERE user_id = @UserId AND stock_id = @StockId;";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@StockId", stockId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
        public async Task<User_StockEntity?> GetByUserIdAndStockIdAsync(int userId, int stockId)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"
        SELECT user_id, stock_id, stockStatus, stockAmount
        FROM user_stock
        WHERE user_id = @UserId AND stock_id = @StockId;";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@StockId", stockId);

                await conn.OpenAsync();
                var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new User_StockEntity
                    {
                        UserId = reader.GetInt32("user_id"),
                        StockId = reader.GetInt32("stock_id"),
                        StockStatus = (StockStatus)reader.GetInt32("stockStatus"),
                        StockAmount = reader.IsDBNull(reader.GetOrdinal("stockAmount")) ? null : reader.GetInt32("stockAmount")
                    };
                }

                return null; 
            }
        }

    }
}
