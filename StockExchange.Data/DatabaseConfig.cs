using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Data
{
    public abstract class DatabaseConfig
    {
        public readonly string _connectionString;

        public DatabaseConfig(string connectionString)
        {
            _connectionString = connectionString;
        }
    }
}
