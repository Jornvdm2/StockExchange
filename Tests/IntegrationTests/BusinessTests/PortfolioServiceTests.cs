using Microsoft.Extensions.Logging.Abstractions;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Tests.IntegrationTests.BusinessTests
{
    public class PortfolioServiceTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly PortfolioService _portfolioService;
        private readonly TestDatabaseFixture _fixture;

        public PortfolioServiceTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;

            _portfolioService = new PortfolioService(
                _fixture.GetUserStockRepository(),
                _fixture.GetStockRepository(),
                _fixture.GetTransactionService(),
                _fixture.GetStockPriceService(),
                NullLogger<PortfolioService>.Instance
            );
        }

        [Fact]
        public async Task GetPortfolioAsync_ReturnsUserPortfolio()
        {
            int userId = 1; 

            var portfolio = await _portfolioService.GetPortfolioAsync(userId);

            Assert.NotNull(portfolio);
            Assert.Equal(userId, portfolio.UserId);
            Assert.NotNull(portfolio.Holdings);
        }

        [Fact]
        public async Task BuyStockAsync_WithValidStock_AddsStockAndTransaction()
        {
            int userId = 1;
            string ticker = "TESTSTOCK"; 
            int quantity = 5;

            var result = await _portfolioService.BuyStockAsync(userId, ticker, quantity);

            Assert.True(result);

            var portfolio = await _portfolioService.GetPortfolioAsync(userId);
            Assert.Contains(portfolio.Holdings, h => h.Ticker == ticker && h.Quantity >= quantity);
        }

        [Fact]
        public async Task BuyStockAsync_WithInvalidTicker_ReturnsFalse()
        {
            int userId = 1;
            string invalidTicker = "INVALID";
            int quantity = 5;

            var result = await _portfolioService.BuyStockAsync(userId, invalidTicker, quantity);

            Assert.False(result);
        }

        [Fact]
        public async Task SellStockAsync_WithValidStock_DecreasesStockAmount()
        {
            int userId = 1;
            string ticker = "TESTSTOCK"; 
            int quantity = 2;

            await _portfolioService.SellStockAsync(userId, ticker, quantity);

            var portfolio = await _portfolioService.GetPortfolioAsync(userId);
            var holding = portfolio.Holdings.Find(h => h.Ticker == ticker);

            Assert.NotNull(holding);
            Assert.True(holding.Quantity >= 0);
        }

        [Fact]
        public async Task SellStockAsync_WithInvalidTicker_Throws()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await _portfolioService.SellStockAsync(1, "INVALID", 1);
            });
        }

        [Fact]
        public async Task GetStockWithOwnerAsync_ReturnsStockWithQuantity()
        {
            int userId = 1;
            string ticker = "TESTSTOCK";

            var stock = await _portfolioService.GetStockWithOwnerAsync(userId, ticker);

            Assert.NotNull(stock);
            Assert.Equal(ticker, stock.Ticker);
            Assert.True(stock.QuantityOwned >= 0);
        }
    }
}

