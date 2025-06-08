using System;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;

namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class StockRepositoryTests
    {
        private const string ConnectionString = "server=localhost;port=3306;database=stock_exchangetest;user=root;password=;";

        private StockRepository GetRepository()
        {
            return new StockRepository(ConnectionString);
        }

        [Fact]
        public async Task AddStockAsync_WithNewStock_AddsStock()
        {
            // Arrange
            var repo = GetRepository();
            var stock = new Stock
            {
                Name = "Test Company " + Guid.NewGuid().ToString("N").Substring(0, 5),
                Ticker = "TEST" + Guid.NewGuid().ToString("N").Substring(0, 4)
            };

            // Act
            await repo.AddStockAsync(stock);

            // Assert
            Assert.True(stock.Id > 0);
        }

        [Fact]
        public async Task GetStockByTickerAsync_WithValidTicker_ReturnsStock()
        {
            // Arrange
            var repo = GetRepository();
            var knownTicker = "TESTc211"; 

            // Act
            var stock = await repo.GetStockByTickerAsync(knownTicker);

            // Assert
            Assert.NotNull(stock);
            Assert.Equal(knownTicker, stock.Ticker);
        }

        [Fact]
        public async Task GetStockByIdAsync_WithValidId_ReturnsStock()
        {
            // Arrange
            var repo = GetRepository();
            var knownId = 1; 

            // Act
            var stock = await repo.GetStockByIdAsync(knownId);

            // Assert
            Assert.NotNull(stock);
            Assert.Equal(knownId, stock.Id);
        }

        [Fact]
        public async Task SearchStocksAsync_WithQuery_ReturnsResults()
        {
            // Arrange
            var repo = GetRepository();
            var query = "T"; 

            // Act
            var results = await repo.SearchStocksAsync(query);

            // Assert
            Assert.NotEmpty(results);
        }

    }
}
