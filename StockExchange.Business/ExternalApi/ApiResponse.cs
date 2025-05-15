using Newtonsoft.Json;
using System.Collections.Generic;

namespace StockExchange.Business.ExternalApi
{
    public class ApiResponse
    {
        [JsonProperty("Time Series (Daily)")]
        public Dictionary<string, StockPriceData> TimeSeriesDaily { get; set; }

        [JsonProperty("Time Series (5min)")]
        public Dictionary<string, StockPriceData> TimeSeries5Min { get; set; }

        [JsonProperty("Weekly Time Series")]
        public Dictionary<string, StockPriceData> TimeSeriesWeekly { get; set; }

    }
}
