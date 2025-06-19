using StockExchange.Business.Interfaces;
using MySql.Data.MySqlClient;
using StockExchange.Business.Domain;
using System.Data;
using Microsoft.Extensions.Logging;

namespace StockExchange.Data.Repositories
{
    public class User_StockRepository : DatabaseConfig, IUser_StockRepository
    {
        private readonly ILogger<User_StockRepository> _logger;

        public User_StockRepository(string connectionString, ILogger<User_StockRepository> logger)
            : base(connectionString)
        {
            _logger = logger;
        }

        public async Task AddStockAsync(UserStock userStock)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add stock for user {UserId} and stock {StockId}", userStock.UserId, userStock.StockId);
                throw;
            }
        }

        public async Task IncreaseStockAmountAsync(UserStock userStock)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to increase stock amount for user {UserId} and stock {StockId}", userStock.UserId, userStock.StockId);
                throw;
            }
        }

        public async Task DecreaseStockAmountAsync(UserStock userStock)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string query = @"
                    UPDATE user_stock
                    SET stockAmount = stockAmount - @StockAmount,
                        stockStatus = @StockStatus
                    WHERE user_id = @UserId AND stock_id = @StockId AND stockStatus = @StockStatus;";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userStock.UserId);
                cmd.Parameters.AddWithValue("@StockId", userStock.StockId);
                cmd.Parameters.AddWithValue("@StockStatus", (int)userStock.StockStatus);
                cmd.Parameters.AddWithValue("@StockAmount", userStock.StockAmount);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to decrease stock amount for user {UserId} and stock {StockId}", userStock.UserId, userStock.StockId);
                throw;
            }
        }

        public async Task<List<UserStock>> GetByUserIdAndStatusAsync(int userId, StockStatus status)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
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
                    var domainModel = new UserStock
                    {
                        UserId = reader.GetInt32("user_id"),
                        StockId = reader.GetInt32("stock_id"),
                        StockStatus = (StockStatus)reader.GetInt32(reader.GetOrdinal("stockStatus")),
                        StockAmount = reader.IsDBNull(reader.GetOrdinal("stockAmount")) ? null : reader.GetInt32("stockAmount")
                    };

                    userStocks.Add(domainModel);
                }

                return userStocks;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get stocks for user {UserId} with status {Status}", userId, status);
                throw;
            }
        }

        public async Task DeleteStockAsync(int userId, int stockId)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string query = "DELETE FROM user_stock WHERE user_id = @UserId AND stock_id = @StockId;";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@StockId", stockId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete stock {StockId} for user {UserId}", stockId, userId);
                throw;
            }
        }

        public async Task<UserStock?> GetStockByUserIdAndStockIdAndStatusAsync(int userId, int stockId, StockStatus status)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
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
                    return new UserStock
                    {
                        UserId = reader.GetInt32("user_id"),
                        StockId = reader.GetInt32("stock_id"),
                        StockStatus = (StockStatus)reader.GetInt32(reader.GetOrdinal("stockStatus")),
                        StockAmount = reader.IsDBNull(reader.GetOrdinal("stockAmount")) ? null : reader.GetInt32("stockAmount")
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get stock {StockId} for user {UserId} with status {Status}", stockId, userId, status);
                throw;
            }
        }
    }
}
