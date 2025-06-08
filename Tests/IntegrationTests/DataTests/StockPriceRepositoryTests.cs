using System;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;
using System.Collections.Generic;

namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class StockPriceRepositoryTests
    {
        private const string ConnectionString = "server=localhost;port=3306;database=stock_exchangetest;user=root;password=;";

        private StockPriceRepository GetRepository()
        {
            return new StockPriceRepository(ConnectionString);
        }

        [Fact]
        public async Task AddStockPriceAsync_WithNewStockPrice_AddsPrice()
        {
            // Arrange
            var repo = GetRepository();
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
            await repo.AddStockPriceAsync(price);

            var latest = await repo.GetLatestPriceForStockAsync(price.StockId, DateTime.UtcNow.AddMinutes(1));

            // Assert 
            Assert.NotNull(latest);
            Assert.Equal(price.Close, latest.Close);
        }


        [Fact]
        public async Task GetLatestPriceForStockAsync_WithValidStockId_ReturnsPrice()
        {
            // Arrange
            var repo = GetRepository();
            var stockId = 1; 
            var currentTime = DateTime.UtcNow.AddMinutes(1); 

            // Act
            var price = await repo.GetLatestPriceForStockAsync(stockId, currentTime);

            // Assert
            Assert.NotNull(price);
            Assert.Equal(stockId, price.StockId);
            Assert.True(price.Timestamp <= currentTime);
        }

        [Fact]
        public async Task GetLatestPriceForStockAsync_WithNoPrices_ReturnsNull()
        {
            // Arrange
            var repo = GetRepository();
            var stockId = 2;
            var currentTime = DateTime.UtcNow;

            // Act
            var price = await repo.GetLatestPriceForStockAsync(stockId, currentTime);

            // Assert
            Assert.Null(price);
        }
    }
}
