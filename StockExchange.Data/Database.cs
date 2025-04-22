using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Data
{
    public class Database
    {
        public readonly string _connectionString;

        public Database(string connectionString)
        {
            _connectionString = connectionString;
        }
    }
}
