using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Domain;
using Microsoft.Extensions.Logging;

namespace StockExchange.Data.Repositories
{
    public class StockPriceRepository : DatabaseConfig, IStockPriceRepository
    {
        private readonly ILogger<StockPriceRepository> _logger;

        public StockPriceRepository(string connectionString, ILogger<StockPriceRepository> logger)
            : base(connectionString)
        {
            _logger = logger;
        }

        public async Task AddStockPriceAsync(StockPrice price)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                const string query = @"
                    INSERT INTO StockPrice (Stock_Id, Timestamp, Open, High, Low, Close, Volume, `Interval`) 
                    VALUES (@StockId, @Timestamp, @Open, @High, @Low, @Close, @Volume, @Interval)";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StockId", price.StockId);
                cmd.Parameters.AddWithValue("@Timestamp", price.Timestamp);
                cmd.Parameters.AddWithValue("@Open", price.Open);
                cmd.Parameters.AddWithValue("@High", price.High);
                cmd.Parameters.AddWithValue("@Low", price.Low);
                cmd.Parameters.AddWithValue("@Close", price.Close);
                cmd.Parameters.AddWithValue("@Volume", price.Volume);
                cmd.Parameters.AddWithValue("@Interval", price.Interval);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add stock price: {@Price}", price);
                throw;
            }
        }

        public async Task DeleteStockPricesAsync(int stockId)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                const string query = "DELETE FROM StockPrice WHERE Stock_Id = @StockId;";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StockId", stockId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete stock prices for StockId: {StockId}", stockId);
                throw;
            }
        }

        public async Task<StockPrice> GetLatestPriceForStockAsync(int stockId, DateTime currentTime)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                const string query = @"
                    SELECT Id, Stock_Id, Timestamp, Open, High, Low, Close, Volume, `Interval`
                    FROM StockPrice
                    WHERE Stock_Id = @StockId
                    AND Timestamp <= @CurrentTime
                    ORDER BY Timestamp DESC
                    LIMIT 1;";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StockId", stockId);
                cmd.Parameters.AddWithValue("@CurrentTime", currentTime);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new StockPrice
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        StockId = Convert.ToInt32(reader["Stock_Id"]),
                        Timestamp = Convert.ToDateTime(reader["Timestamp"]),
                        Open = Convert.ToDecimal(reader["Open"]),
                        High = Convert.ToDecimal(reader["High"]),
                        Low = Convert.ToDecimal(reader["Low"]),
                        Close = Convert.ToDecimal(reader["Close"]),
                        Volume = Convert.ToInt64(reader["Volume"]),
                        Interval = reader["Interval"].ToString()
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get latest price for StockId: {StockId} at time: {Time}", stockId, currentTime);
                throw;
            }
        }

        public async Task<List<StockPrice>> GetStockPriceDataForRangeAsync(int stockId, string range)
        {
            var result = new List<StockPrice>();

            try
            {
                using var conn = new MySqlConnection(_connectionString);
                string interval;
                DateTime fromDate = DateTime.UtcNow;

                switch (range.ToLower())
                {
                    case "1d":
                    case "1w":
                        interval = "5min";
                        fromDate = range.ToLower() == "1d"
                            ? DateTime.UtcNow.AddDays(-1)
                            : DateTime.UtcNow.AddDays(-7);
                        break;
                    case "1m":
                        interval = "daily";
                        fromDate = DateTime.UtcNow.AddMonths(-1);
                        break;
                    case "1y":
                        interval = "weekly";
                        fromDate = DateTime.UtcNow.AddYears(-1);
                        break;
                    default:
                        throw new ArgumentException("Invalid range provided. Use: 1d, 1w, 1m, or 1y.");
                }

                const string query = @"
                    SELECT Id, Stock_Id, Timestamp, Open, High, Low, Close, Volume, `Interval`
                    FROM StockPrice
                    WHERE Stock_Id = @StockId
                    AND `Interval` = @Interval
                    AND Timestamp >= @FromDate
                    ORDER BY Timestamp ASC;";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StockId", stockId);
                cmd.Parameters.AddWithValue("@Interval", interval);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new StockPrice
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        StockId = Convert.ToInt32(reader["Stock_Id"]),
                        Timestamp = Convert.ToDateTime(reader["Timestamp"]),
                        Open = Convert.ToDecimal(reader["Open"]),
                        High = Convert.ToDecimal(reader["High"]),
                        Low = Convert.ToDecimal(reader["Low"]),
                        Close = Convert.ToDecimal(reader["Close"]),
                        Volume = Convert.ToInt64(reader["Volume"]),
                        Interval = reader["Interval"].ToString()
                    });
                }

                return result;
            }
            catch (ArgumentException argEx)
            {
                _logger.LogWarning(argEx, "Range parameter invalid: {Range}", range);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get stock price data for StockId: {StockId}, Range: {Range}", stockId, range);
                throw;
            }
        }
    }
}
