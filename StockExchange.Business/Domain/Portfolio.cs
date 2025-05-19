using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Domain
{
    public class Portfolio
    {
        public int UserId { get; set; }
        public List<StockHolding> Holdings { get; set; } = new List<StockHolding>();
    }
}
