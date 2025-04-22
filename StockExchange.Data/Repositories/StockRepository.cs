using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using StockExchange.Data;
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
}


