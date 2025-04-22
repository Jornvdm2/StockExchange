using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Data.Entities
{
    public class StockEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Ticker { get; set; }
    }
}
