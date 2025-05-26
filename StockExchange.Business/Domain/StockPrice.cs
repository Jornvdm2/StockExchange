
namespace StockExchange.Business.Domain
{
    public class StockPrice
    {
        public int Id { get; set; }
        public int StockId { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public long Volume { get; set; }
        public string Interval { get; set; }
    }
}
