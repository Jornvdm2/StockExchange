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

        public async Task AddStockAsync(User_StockEntity userStock)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"
                INSERT INTO user_stock (user_id, stock_id, stockStatus, stockAmount)
                VALUES (@UserId, @StockId, @StockStatus, @StockAmount);";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userStock.UserId);
                cmd.Parameters.AddWithValue("@StockId", userStock.StockId);
                cmd.Parameters.AddWithValue("@StockStatus", (int)userStock.StockStatus);
                cmd.Parameters.AddWithValue("@StockAmount", userStock.StockAmount);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task SellStockAsync(User_StockEntity userStock)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"
                INSERT INTO user_stock (user_id, stock_id, stockStatus, stockAmount)
                VALUES (@UserId, @StockId, @StockStatus, @StockAmount);";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userStock.UserId);
                cmd.Parameters.AddWithValue("@StockId", userStock.StockId);
                cmd.Parameters.AddWithValue("@StockStatus", (int)userStock.StockStatus);
                cmd.Parameters.AddWithValue("@StockAmount", userStock.StockAmount);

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
    }
}
