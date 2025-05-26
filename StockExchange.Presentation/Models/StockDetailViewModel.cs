namespace StockExchange.Presentation.Models
{
    public class StockDetailViewModel
    {
        public int StockId { get; set; }
        public string Name { get; set; }
        public string Ticker { get; set; }
        public int? QuantityOwned { get; set; }
        public decimal CurrentPrice { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
