using Microsoft.Extensions.Configuration;
using StockExchange.Business.ExternalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Tests.IntegrationTests.BusinessTests
{
    public class AlphaVantageClientTests
    {
        private readonly string _apiKey;

        public AlphaVantageClientTests()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            _apiKey = configuration["AlphaVantage:ApiKey"];
        }

        [Fact]
        public async Task GetDailyStockDataAsync_WithValidSymbol_ReturnsData()
        {
            // Arrange
            var httpClient = new HttpClient();
            var client = new AlphaVantageClient(httpClient, _apiKey);

            // Act
            var result = await client.GetDailyStockDataAsync("AMSC");

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.TimeSeriesDaily);
            Assert.True(result.TimeSeriesDaily.Count > 0);
        }
    }
}
