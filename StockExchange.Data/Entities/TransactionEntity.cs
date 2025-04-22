using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Data.Entities
{
    public enum TransactionType
    {
        Buy,  
        Sell  
    }
    public class TransactionEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int StockId { get; set; }
        public TransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
