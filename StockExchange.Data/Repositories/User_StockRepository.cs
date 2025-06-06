using StockExchange.Data.Entities;
using StockExchange.Business.Interfaces;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;
using StockExchange.Business.Domain;
using System.Data;

namespace StockExchange.Data.Repositories
{
    public class User_StockRepository : Database, IUser_StockRepository
    {
        public User_StockRepository(string connectionString) : base(connectionString) { }

        public async Task UpdateStockAsync(UserStock userStock, bool isAdding)
        {
            var entity = new User_StockEntity
            {
                UserId = userStock.UserId,
                StockId = userStock.StockId,
                StockStatus = (int)userStock.StockStatus,
                StockAmount = userStock.StockAmount
            };

            int amountChange = isAdding ? userStock.StockAmount ?? 0 : -(userStock.StockAmount ?? 0);

            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO user_stock (user_id, stock_id, stockStatus, stockAmount)
                    VALUES (@UserId, @StockId, @StockStatus, @StockAmount)
                    ON DUPLICATE KEY UPDATE
                        stockAmount = stockAmount + @AmountChange,
                        stockStatus = @StockStatus;";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", entity.UserId);
                cmd.Parameters.AddWithValue("@StockId", entity.StockId);
                cmd.Parameters.AddWithValue("@StockStatus", entity.StockStatus);
                cmd.Parameters.AddWithValue("@StockAmount", entity.StockAmount);
                cmd.Parameters.AddWithValue("@AmountChange", amountChange);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<List<UserStock>> GetByUserIdAndStatusAsync(int userId, StockStatus status)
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

                var userStocks = new List<UserStock>();

                while (await reader.ReadAsync())
                {
                    var entity = new User_StockEntity
                    {
                        UserId = reader.GetInt32("user_id"),
                        StockId = reader.GetInt32("stock_id"),
                        StockStatus = reader.GetInt32("stockStatus"),
                        StockAmount = reader.IsDBNull(reader.GetOrdinal("stockAmount")) ? null : reader.GetInt32("stockAmount")
                    };

                    var domainModel = new UserStock
                    {
                        UserId = entity.UserId,
                        StockId = entity.StockId,
                        StockStatus = (StockStatus)entity.StockStatus,
                        StockAmount = entity.StockAmount
                    };

                    userStocks.Add(domainModel);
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

        public async Task<UserStock?> GetByUserIdAndStockIdAsync(int userId, int stockId)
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
                    var entity = new User_StockEntity
                    {
                        UserId = reader.GetInt32("user_id"),
                        StockId = reader.GetInt32("stock_id"),
                        StockStatus = reader.GetInt32("stockStatus"),
                        StockAmount = reader.IsDBNull(reader.GetOrdinal("stockAmount")) ? null : reader.GetInt32("stockAmount")
                    };

                    return new UserStock
                    {
                        UserId = entity.UserId,
                        StockId = entity.StockId,
                        StockStatus = (StockStatus)entity.StockStatus,
                        StockAmount = entity.StockAmount
                    };
                }

                return null;
            }
        }
    }
}
