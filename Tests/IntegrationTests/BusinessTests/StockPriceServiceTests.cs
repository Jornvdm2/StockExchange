using Microsoft.Extensions.Logging.Abstractions;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using StockExchange.Tests.IntegrationTests;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace StockExchange.Tests.IntegrationTests.BusinessTests
{
    public class StockPriceServiceTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly StockPriceService _service;
        private readonly int _testStockId = 1; 

        public StockPriceServiceTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;

            _service = new StockPriceService(
                _fixture.GetStockPriceRepository(),
                new LocalAlphaVantageClient(),
                NullLogger<StockPriceService>.Instance
            );
        }

        [Fact]
        public async Task SaveTimeSeriesAsync_ShouldSaveDailyPricesToDb()
        {
            // Arrange
            string symbol = "TEST";
            string interval = "daily";

            // Act
            await _service.SaveTimeSeriesAsync(symbol, _testStockId, interval);

            // Assert
            var latestPrice = await _service.GetLatestPriceAsync(_testStockId);

            Assert.NotNull(latestPrice);
            Assert.Equal(_testStockId, latestPrice.StockId);
            Assert.Equal(interval, latestPrice.Interval);
            Assert.Equal(105, latestPrice.Close); 
        }

        [Fact]
        public async Task GetLatestPriceAsync_ShouldReturnNull_IfNoPrice()
        {
            // Arrange
            int unknownStockId = 999999; 

            // Act
            var price = await _service.GetLatestPriceAsync(unknownStockId);

            // Assert
            Assert.Null(price);
        }

        [Fact]
        public async Task DeleteStockPricesAsync_ShouldRemovePrices()
        {
            // Arrange
            string symbol = "TEST";
            string interval = "daily";

            await _service.SaveTimeSeriesAsync(symbol, _testStockId, interval);

            var priceBeforeDelete = await _service.GetLatestPriceAsync(_testStockId);
            Assert.NotNull(priceBeforeDelete);

            // Act
            await _service.DeleteStockPricesAsync(_testStockId);

            // Assert
            var priceAfterDelete = await _service.GetLatestPriceAsync(_testStockId);
            Assert.Null(priceAfterDelete);
        }

        [Fact]
        public async Task GetHistoricalPricesAsync_ShouldReturnPricesForRange()
        {
            // Arrange
            string symbol = "TEST";
            string interval = "daily";
            string range = "1m";

            await _service.SaveTimeSeriesAsync(symbol, _testStockId, interval);

            // Act
            var prices = await _service.GetHistoricalPricesAsync(_testStockId, range);

            // Assert
            Assert.NotNull(prices);
            Assert.NotEmpty(prices);
            Assert.All(prices, p => Assert.Equal(_testStockId, p.StockId));
        }
    }
}
