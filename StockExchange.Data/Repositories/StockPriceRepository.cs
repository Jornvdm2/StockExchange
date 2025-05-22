using StockExchange.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StockExchange.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace StockExchange.Data.Repositories
{
    public class StockPriceRepository : Database, IStockPriceRepository
    {
        public StockPriceRepository(string connectionString) : base(connectionString) { }
        public async Task AddStockPriceAsync(StockPriceEntity price)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO StockPrice (Stock_Id, Timestamp, Open, High, Low, Close, Volume, `Interval`) VALUES (@StockId, @Timestamp, @Open, @High, @Low, @Close, @Volume, @Interval)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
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
        }

        public async Task<StockPriceEntity> GetLatestPriceForStockAsync(int stockId, DateTime currentTime)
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
                        return new StockPriceEntity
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
                }
            }

            return null;
        }

    }
}
