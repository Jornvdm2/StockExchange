using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StockExchange.Business.Domain;
using StockExchange.Data;
using Microsoft.EntityFrameworkCore;
using System.Data;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Domain;
using MySqlX.XDevAPI.Common;


namespace StockExchange.Data.Repositories
{
    public class StockRepository : DatabaseConfig, IStockRepository
    {
        public StockRepository(string connectionString) : base(connectionString) { }


        public async Task<Stock> GetStockByTickerAsync(string ticker)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Ticker FROM Stock WHERE Ticker = @Ticker";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ticker", ticker);

                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Stock
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Ticker = reader["Ticker"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        public async Task DeleteStockAsync(int stockId)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "DELETE FROM Stock WHERE Id = @StockId;";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StockId", stockId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<List<Stock>> GetAllStocksAsync()
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Ticker FROM Stock";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                var result = new List<Stock>();
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new Stock
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Ticker = reader["Ticker"].ToString()
                        });
                    }
                }
                return result;
            }
        }

        public async Task<Stock> GetStockByIdAsync(int id)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Ticker FROM Stock WHERE Id = @Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Stock
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Ticker = reader["Ticker"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        public async Task AddStockAsync(Stock stock)
        {
            var entity = new Stock
            {
                Name = stock.Name,
                Ticker = stock.Ticker
            };
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO Stock (Name, Ticker) VALUES (@Name, @Ticker); SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", entity.Name);
                cmd.Parameters.AddWithValue("@Ticker", entity.Ticker);

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                stock.Id = Convert.ToInt32(result);
            }
        }

        public async Task<List<Stock>> SearchStocksAsync(string query)
        {
            var stocks = new List<Stock>();

            using (var conn = new MySqlConnection(_connectionString))
            {
                string sql = @"SELECT Id, Name, Ticker 
                       FROM Stock 
                       WHERE Name LIKE @Query OR Ticker LIKE @Query 
                       ORDER BY Name";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Query", query + "%");

                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            stocks.Add(new Stock
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                Ticker = reader.GetString("Ticker")
                            });
                        }
                    }
                }
            }

            return stocks;
        }

    }
}


