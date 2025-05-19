using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using StockExchange.Data;
using Microsoft.EntityFrameworkCore;
using System.Data;


namespace StockExchange.Data.Repositories
{
    public class StockRepository : Database, IStockRepository
    {
        public StockRepository(string connectionString) : base(connectionString) { }


        public async Task<StockEntity> GetStockByTickerAsync(string ticker)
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
                        return new StockEntity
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

        public async Task<StockEntity> GetStockByIdAsync(int id)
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
                        return new StockEntity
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

        public async Task<List<StockEntity>> GetAllStocksAsync()
        {
            var stocks = new List<StockEntity>();

            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Ticker FROM Stock";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        stocks.Add(new StockEntity
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Ticker = reader["Ticker"].ToString()
                        });
                    }
                }
            }

            return stocks;
        }

        public async Task AddStockAsync(StockEntity stock)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO Stock (Name, Ticker) VALUES (@Name, @Ticker); SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", stock.Name);
                cmd.Parameters.AddWithValue("@Ticker", stock.Ticker);

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                stock.Id = Convert.ToInt32(result);
            }
        }

        public async Task<IEnumerable<StockEntity>> SearchStocksAsync(string query)
        {
            var stocks = new List<StockEntity>();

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
                            stocks.Add(new StockEntity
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


