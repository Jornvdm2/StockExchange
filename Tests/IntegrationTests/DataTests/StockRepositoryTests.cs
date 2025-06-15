using System;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;
using Microsoft.Extensions.Configuration;
using StockExchange.Business.Interfaces;

namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class StockRepositoryTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly IStockRepository _repo;

        public StockRepositoryTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _repo = _fixture.GetStockRepository();
        }

        [Fact]
        public async Task AddStockAsync_WithNewStock_AddsStock()
        {
            // Arrange
            var stock = new Stock
            {
                Name = "Test Company " + Guid.NewGuid().ToString("N").Substring(0, 5),
                Ticker = "TEST" + Guid.NewGuid().ToString("N").Substring(0, 4)
            };

            // Act
            await _repo.AddStockAsync(stock);

            // Assert
            Assert.True(stock.Id > 0);
        }

        [Fact]
        public async Task GetStockByTickerAsync_WithValidTicker_ReturnsStock()
        {
            // Arrange
            var knownTicker = "TESTSTOCK"; 

            // Act
            var stock = await _repo.GetStockByTickerAsync(knownTicker);

            // Assert
            Assert.NotNull(stock);
            Assert.Equal(knownTicker, stock.Ticker);
        }

        [Fact]
        public async Task GetStockByIdAsync_WithValidId_ReturnsStock()
        {
            // Arrange
            var knownId = 1; 

            // Act
            var stock = await _repo.GetStockByIdAsync(knownId);

            // Assert
            Assert.NotNull(stock);
            Assert.Equal(knownId, stock.Id);
        }

        [Fact]
        public async Task SearchStocksAsync_WithQuery_ReturnsResults()
        {
            // Arrange
            var query = "T"; 

            // Act
            var results = await _repo.SearchStocksAsync(query);

            // Assert
            Assert.NotEmpty(results);
        }

    }
}
