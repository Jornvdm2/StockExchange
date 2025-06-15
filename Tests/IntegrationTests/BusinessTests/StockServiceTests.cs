using Microsoft.Extensions.Logging.Abstractions;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace StockExchange.Tests.IntegrationTests.BusinessTests
{
    public class StockServiceTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly StockService _stockService;
        private readonly TestDatabaseFixture _fixture;

        public StockServiceTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;

            _stockService = new StockService(
                new LocalAlphaVantageClient(),
                _fixture.GetStockRepository(),
                _fixture.GetStockPriceService(),
                NullLogger<StockService>.Instance
            );
        }

        [Fact]
        public async Task SaveStockDataAsync_WithNewSymbol_AddsStockAndPrices()
        {
            // Arrange
            string symbol = "TESTSTOCK";

            var existing = await _stockService.GetStockByTickerAsync(symbol);
            if (existing != null)
            {
                await _stockService.DeleteStockAsync(existing.Id);
            }

            // Act
            await _stockService.SaveStockDataAsync(symbol);

            var stock = await _stockService.GetStockByTickerAsync(symbol);

            // Assert
            Assert.NotNull(stock);
            Assert.Equal(symbol, stock.Ticker);
        }

        [Fact]
        public async Task SearchStocksAsync_WithExistingQuery_ReturnsMatchingStocks()
        {
            // Arrange
            string query = "Test";

            // Act
            var results = await _stockService.SearchStocksAsync(query);

            // Assert
            Assert.NotNull(results);
            Assert.NotEmpty(results);
        }

        [Fact]
        public async Task GetAllStocksAsync_ReturnsListOfStocks()
        {
            // Act
            var stocks = await _stockService.GetAllStocksAsync();

            // Assert
            Assert.NotNull(stocks);
            Assert.NotEmpty(stocks);
        }

        [Fact]
        public async Task DeleteStockAsync_RemovesStockAndPrices()
        {
            // Arrange
            string symbol = "DELETESTOC";
            await _stockService.SaveStockDataAsync(symbol);

            var stock = await _stockService.GetStockByTickerAsync(symbol);
            Assert.NotNull(stock);

            // Act
            await _stockService.DeleteStockAsync(stock.Id);

            // Assert
            var deletedStock = await _stockService.GetStockByTickerAsync(symbol);
            Assert.Null(deletedStock);
        }

        [Fact]
        public async Task GetStockByTickerAsync_WithNonExistingTicker_ReturnsNull()
        {
            // Arrange
            string nonExistentTicker = "NONEXISTENT";

            // Act
            var stock = await _stockService.GetStockByTickerAsync(nonExistentTicker);

            // Assert
            Assert.Null(stock);
        }
    }
}
