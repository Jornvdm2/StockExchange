using StockExchange.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StockExchange.Business.Interfaces;
using Microsoft.EntityFrameworkCore;
using StockExchange.Business.Domain;

namespace StockExchange.Data.Repositories
{
    public class StockPriceRepository : Database, IStockPriceRepository
    {
        public StockPriceRepository(string connectionString) : base(connectionString) { }
        public async Task AddStockPriceAsync(StockPrice price) 
        {
            var entity = new StockPriceEntity
            {
                StockId = price.StockId,
                Timestamp = price.Timestamp,
                Open = price.Open,
                High = price.High,
                Low = price.Low,
                Close = price.Close,
                Volume = price.Volume,
                Interval = price.Interval
            };

            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO StockPrice (Stock_Id, Timestamp, Open, High, Low, Close, Volume, `Interval`) VALUES (@StockId, @Timestamp, @Open, @High, @Low, @Close, @Volume, @Interval)";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@StockId", entity.StockId);
                cmd.Parameters.AddWithValue("@Timestamp", entity.Timestamp);
                cmd.Parameters.AddWithValue("@Open", entity.Open);
                cmd.Parameters.AddWithValue("@High", entity.High);
                cmd.Parameters.AddWithValue("@Low", entity.Low);
                cmd.Parameters.AddWithValue("@Close", entity.Close);
                cmd.Parameters.AddWithValue("@Volume", entity.Volume);
                cmd.Parameters.AddWithValue("@Interval", entity.Interval);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<StockPrice> GetLatestPriceForStockAsync(int stockId, DateTime currentTime) 
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = @"
                SELECT Id, Stock_Id, Timestamp, Open, High, Low, Close, Volume, `Interval`
                FROM StockPrice
                WHERE Stock_Id = @StockId
                AND Timestamp <= @CurrentTime
                ORDER BY Timestamp DESC
                LIMIT 1;";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StockId", stockId);
                cmd.Parameters.AddWithValue("@CurrentTime", currentTime);
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        var entity = new StockPriceEntity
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

                        return new StockPrice
                        {
                            Id = entity.Id,
                            StockId = entity.StockId,
                            Timestamp = entity.Timestamp,
                            Open = entity.Open,
                            High = entity.High,
                            Low = entity.Low,
                            Close = entity.Close,
                            Volume = entity.Volume,
                            Interval = entity.Interval
                        };
                    }
                }
            }
            return null;
        }

        public async Task<List<StockPrice>> GetStockPriceDataForRangeAsync(int stockId, string range)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string interval;
                DateTime fromDate = DateTime.UtcNow;

                switch (range.ToLower())
                {
                    case "1d":
                    case "1w":
                        interval = "5min";
                        fromDate = range.ToLower() == "1d" ? DateTime.UtcNow.AddDays(-1) : DateTime.UtcNow.AddDays(-7);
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

                string query = @"
                SELECT Id, Stock_Id, Timestamp, Open, High, Low, Close, Volume, `Interval`
                FROM StockPrice
                WHERE Stock_Id = @StockId
                AND `Interval` = @Interval
                AND Timestamp >= @FromDate
                ORDER BY Timestamp ASC;";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StockId", stockId);
                cmd.Parameters.AddWithValue("@Interval", interval);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);

                var result = new List<StockPrice>();

                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var entity = new StockPriceEntity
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

                        result.Add(new StockPrice
                        {
                            Id = entity.Id,
                            StockId = entity.StockId,
                            Timestamp = entity.Timestamp,
                            Open = entity.Open,
                            High = entity.High,
                            Low = entity.Low,
                            Close = entity.Close,
                            Volume = entity.Volume,
                            Interval = entity.Interval
                        });
                    }
                }

                return result;
            }
        }

    }
}
