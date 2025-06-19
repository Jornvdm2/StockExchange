using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Data;

namespace StockExchange.Data.Repositories
{
    public class StockRepository : DatabaseConfig, IStockRepository
    {
        private readonly ILogger<StockRepository> _logger;

        public StockRepository(string connectionString, ILogger<StockRepository> logger) : base(connectionString)
        {
            _logger = logger;
        }

        public async Task<Stock> GetStockByTickerAsync(string ticker)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string query = "SELECT Id, Name, Ticker FROM Stock WHERE Ticker = @Ticker";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ticker", ticker);

                await conn.OpenAsync();
                using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new Stock
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Ticker = reader["Ticker"].ToString()
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get stock by ticker: {Ticker}", ticker);
                throw;
            }
        }

        public async Task DeleteStockAsync(int stockId)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string query = "DELETE FROM Stock WHERE Id = @StockId;";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StockId", stockId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete stock with ID: {StockId}", stockId);
                throw;
            }
        }

        public async Task<List<Stock>> GetAllStocksAsync()
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string query = "SELECT Id, Name, Ticker FROM Stock";
                var cmd = new MySqlCommand(query, conn);
                var result = new List<Stock>();

                await conn.OpenAsync();
                using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new Stock
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Ticker = reader["Ticker"].ToString()
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve all stocks.");
                throw;
            }
        }

        public async Task<Stock> GetStockByIdAsync(int id)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string query = "SELECT Id, Name, Ticker FROM Stock WHERE Id = @Id";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new Stock
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Ticker = reader["Ticker"].ToString()
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get stock by ID: {StockId}", id);
                throw;
            }
        }

        public async Task AddStockAsync(Stock stock)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string query = "INSERT INTO Stock (Name, Ticker) VALUES (@Name, @Ticker); SELECT LAST_INSERT_ID();";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", stock.Name);
                cmd.Parameters.AddWithValue("@Ticker", stock.Ticker);

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                stock.Id = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add stock: {@Stock}", stock);
                throw;
            }
        }

        public async Task<List<Stock>> SearchStocksAsync(string query)
        {
            var stocks = new List<Stock>();

            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string sql = @"
                    SELECT Id, Name, Ticker 
                    FROM Stock 
                    WHERE Name LIKE @Query OR Ticker LIKE @Query 
                    ORDER BY Name";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Query", query + "%");

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    stocks.Add(new Stock
                    {
                        Id = reader.GetInt32("Id"),
                        Name = reader.GetString("Name"),
                        Ticker = reader.GetString("Ticker")
                    });
                }

                return stocks;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to search stocks with query: {Query}", query);
                throw;
            }
        }
    }
}
