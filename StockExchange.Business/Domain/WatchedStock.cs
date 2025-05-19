using StockExchange.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Domain
{
    public class WatchedStock
    {
        public int StockId { get; set; }
        public string StockName { get; set; }
        public string Ticker { get; set; }
    }
}
