namespace StockExchange.Presentation.Models
{
    public class StockDetailViewModel
    {
        public int StockId { get; set; }
        public string Name { get; set; }
        public string Ticker { get; set; }
        public DateTime? PriceTimestamp { get; set; }
        public decimal? Open { get; set; }
        public decimal? High { get; set; }
        public decimal? Low { get; set; }
        public decimal? Close { get; set; }
        public long? Volume { get; set; }
        public int? QuantityOwned { get; set; }
    }
}
