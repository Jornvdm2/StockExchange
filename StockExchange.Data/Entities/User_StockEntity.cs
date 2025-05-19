using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Data.Entities
{
    public enum StockStatus
    {
        Owned,
        Watched
    }
    public class User_StockEntity
    {
        public int UserId { get; set; }
        public int StockId { get; set; }
        public StockStatus StockStatus { get; set; }
        public int? StockAmount { get; set; }
    }
}
