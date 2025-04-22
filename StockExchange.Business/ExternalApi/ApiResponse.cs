using Newtonsoft.Json;
using System.Collections.Generic;

namespace StockExchange.Business.ExternalApi
{
    public class ApiResponse
    {
        [JsonProperty("Time Series (Daily)")]
        public Dictionary<string, StockPriceData> TimeSeries { get; set; }
    }
}
