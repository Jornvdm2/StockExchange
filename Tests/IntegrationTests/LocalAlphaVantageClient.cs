using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Tests.IntegrationTests
{
    public class LocalAlphaVantageClient : IAlphaVantageClient
    {
        public Task<ApiResponse> GetDailyStockDataAsync(string symbol)
        {
            return Task.FromResult(CreateDummyApiResponse());
        }

        public Task<ApiResponse> GetWeeklyStockDataAsync(string symbol)
        {
            return Task.FromResult(CreateDummyApiResponse());
        }

        public Task<ApiResponse> GetIntradayStockDataAsync(string symbol)
        {
            return Task.FromResult(CreateDummyApiResponse());
        }

        public Task<string> GetCompanyNameAsync(string symbol)
        {
            return Task.FromResult("Test Company");
        }

        private ApiResponse CreateDummyApiResponse()
        {
            return new ApiResponse
            {
                TimeSeriesDaily = new Dictionary<string, StockPriceData>
                {
                    {
                        "2025-06-13",
                        new StockPriceData
                        {
                            Open = 100,
                            High = 110,
                            Low = 95,
                            Close = 105,
                            Volume = 10000
                        }
                    }
                },
                TimeSeries5Min = new Dictionary<string, StockPriceData>(),
                TimeSeriesWeekly = new Dictionary<string, StockPriceData>()
            };
        }
    }
}
