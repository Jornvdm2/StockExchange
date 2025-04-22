using StockExchange.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StockExchange.Data.Interfaces;

namespace StockExchange.Data.Repositories
{
    public class StockPriceRepository : Database, IStockPriceRepository
    {
        public StockPriceRepository(string connectionString) : base(connectionString) { }
        public async Task AddStockPriceAsync(StockPriceEntity price)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO StockPrice (Stock_Id, Price, Timestamp) VALUES (@StockId, @Price, @Timestamp)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StockId", price.StockId);
                cmd.Parameters.AddWithValue("@Price", price.Price);
                cmd.Parameters.AddWithValue("@Timestamp", price.Timestamp);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
