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

        public async Task AddStockAsync(UserStock userStock)
        {
            using var conn = new MySqlConnection(_connectionString);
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

        public async Task IncreaseStockAmountAsync(UserStock userStock)
        {
            using var conn = new MySqlConnection(_connectionString);
            string query = @"
        UPDATE user_stock
        SET stockAmount = stockAmount + @StockAmount,
            stockStatus = @StockStatus
        WHERE user_id = @UserId AND stock_id = @StockId;";

            var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserId", userStock.UserId);
            cmd.Parameters.AddWithValue("@StockId", userStock.StockId);
            cmd.Parameters.AddWithValue("@StockStatus", (int)userStock.StockStatus);
            cmd.Parameters.AddWithValue("@StockAmount", userStock.StockAmount);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DecreaseStockAmountAsync(UserStock userStock)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"
            UPDATE user_stock
            SET stockAmount = stockAmount - @StockAmount,
                stockStatus = @StockStatus
            WHERE user_id = @UserId AND stock_id = @StockId;";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userStock.UserId);
                cmd.Parameters.AddWithValue("@StockId", userStock.StockId);
                cmd.Parameters.AddWithValue("@StockStatus", (int)userStock.StockStatus);
                cmd.Parameters.AddWithValue("@StockAmount", userStock.StockAmount);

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

        public async Task<UserStock?> GetStockByUserIdAndStockIdAndStatusAsync(int userId, int stockId, StockStatus status)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"
            SELECT user_id, stock_id, stockStatus, stockAmount
            FROM user_stock
            WHERE user_id = @UserId AND stock_id = @StockId AND stockStatus = @StockStatus;";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@StockId", stockId);
                cmd.Parameters.AddWithValue("@StockStatus", (int)status);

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
