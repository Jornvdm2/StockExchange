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
     

        [Fact]
        public async Task GetDailyStockDataAsync_WithValidSymbol_ReturnsData()
        {
            // Arrange
            var httpClient = new HttpClient();
            var client = new AlphaVantageClient(httpClient, "EMDK0F3XOS8KMNPZ");

            // Act
            var result = await client.GetDailyStockDataAsync("AMSC");

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.TimeSeriesDaily);
            Assert.True(result.TimeSeriesDaily.Count > 0);
        }
    }
}
