using System;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;
using System.Collections.Generic;
using StockExchange.Business.Interfaces;
namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class StockPriceRepositoryTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly IStockPriceRepository _repo;

        public StockPriceRepositoryTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _repo = _fixture.GetStockPriceRepository();
        }

        [Fact]
        public async Task AddStockPriceAsync_WithNewStockPrice_AddsPrice()
        {
            // Arrange
            var price = new StockPrice
            {
                StockId = 1, 
                Timestamp = DateTime.UtcNow,
                Open = 100.5m,
                High = 101.0m,
                Low = 99.5m,
                Close = 100.0m,
                Volume = 1500,
                Interval = "1min"
            };

            // Act
            await _repo.AddStockPriceAsync(price);

            var latest = await _repo.GetLatestPriceForStockAsync(price.StockId, DateTime.UtcNow.AddSeconds(1));

            // Assert 
            Assert.NotNull(latest);
            Assert.Equal(price.Close, latest.Close);
        }


        [Fact]
        public async Task GetLatestPriceForStockAsync_WithValidStockId_ReturnsPrice()
        {
            // Arrange
            var stockId = 1; 
            var currentTime = DateTime.UtcNow.AddMinutes(1); 

            // Act
            var price = await _repo.GetLatestPriceForStockAsync(stockId, currentTime);

            // Assert
            Assert.NotNull(price);
            Assert.Equal(stockId, price.StockId);
            Assert.True(price.Timestamp <= currentTime);
        }

        [Fact]
        public async Task GetLatestPriceForStockAsync_WithNoPrices_ReturnsNull()
        {
            // Arrange
            var stockId = 2;
            var currentTime = DateTime.UtcNow;

            // Act
            var price = await _repo.GetLatestPriceForStockAsync(stockId, currentTime);

            // Assert
            Assert.Null(price);
        }
    }
}
