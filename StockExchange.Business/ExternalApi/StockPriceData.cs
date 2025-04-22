using Newtonsoft.Json;

namespace StockExchange.Business.ExternalApi
{
    public class StockPriceData
    {
        [JsonProperty("4. close")]
        public decimal Close { get; set; }
    }
}

