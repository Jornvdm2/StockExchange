using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StockExchange.Business.Domain;

namespace StockExchange.Data.Entities
{

    public class User_StockEntity
    {
        public int UserId { get; set; }
        public int StockId { get; set; }
        public int StockStatus { get; set; }
        public int? StockAmount { get; set; }
    }
}
