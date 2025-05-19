using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Domain
{
    public class Watchlist
    {
        public int UserId { get; set; }
        public List<WatchedStock> Stocks { get; set; } = new List<WatchedStock>();
    }
}
