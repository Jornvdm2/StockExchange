using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Tests.UnitTests.BusinessTests
{
    public class PortfolioServiceTests
    {
        [Fact]
        public async Task GetPortfolioAsync_UserHasOwnedStocks_ReturnsCorrectPortfolio()
        {
            // Arrange
            var userId = 1;
            var userStocks = new List<UserStock>
            {
                  new UserStock { StockId = 101, StockAmount = 10 },
                  new UserStock { StockId = 102, StockAmount = 5 }
            };

            var mockUserStockRepo = new Mock<IUser_StockRepository>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockTransactionService = new Mock<ITransactionService>();
            var mockPriceService = new Mock<IStockPriceService>();

            mockUserStockRepo.Setup(r => r.GetByUserIdAndStatusAsync(userId, StockStatus.Owned)).ReturnsAsync(userStocks);
            mockStockRepo.Setup(r => r.GetStockByIdAsync(101)).ReturnsAsync(new Stock { Id = 101, Name = "TestStock1", Ticker = "TST1" });
            mockStockRepo.Setup(r => r.GetStockByIdAsync(102)).ReturnsAsync(new Stock { Id = 102, Name = "TestStock2", Ticker = "TST2" });

            var service = new PortfolioService(
                mockUserStockRepo.Object,
                mockStockRepo.Object,
                mockTransactionService.Object,
                mockPriceService.Object,
                NullLogger<PortfolioService>.Instance);

            // Act
            var result = await service.GetPortfolioAsync(userId);

            // Assert
            Assert.Equal(2, result.Holdings.Count);
            Assert.Equal("TST1", result.Holdings[0].Ticker);
            Assert.Equal(10, result.Holdings[0].Quantity);
        }

        [Fact]
        public async Task BuyStockAsync_ValidStock_AddsStockAndRecordsTransaction()
        {
            // Arrange
            var userId = 1;
            var ticker = "TST";
            var quantity = 10;
            var stockEntity = new Stock { Id = 200, Ticker = ticker };

            var mockUserStockRepo = new Mock<IUser_StockRepository>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockTransactionService = new Mock<ITransactionService>();
            var mockPriceService = new Mock<IStockPriceService>();

            mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker)).ReturnsAsync(stockEntity);
            mockPriceService.Setup(p => p.GetLatestPriceAsync(stockEntity.Id)).ReturnsAsync(new StockPrice { Close = 100 });
            mockUserStockRepo
                 .Setup(r => r.GetStockByUserIdAndStockIdAndStatusAsync(userId, stockEntity.Id, StockStatus.Owned))
                 .ReturnsAsync(new UserStock
                      {
                        UserId = userId,
                        StockId = stockEntity.Id,
                        StockStatus = StockStatus.Owned,
                        StockAmount = 5
                      });

            var service = new PortfolioService(mockUserStockRepo.Object,
                mockStockRepo.Object,
                mockTransactionService.Object,
                mockPriceService.Object,
                NullLogger<PortfolioService>.Instance);

            // Act
            var result = await service.BuyStockAsync(userId, ticker, quantity);

            // Assert
            Assert.True(result);
            mockUserStockRepo.Verify(r => r.IncreaseStockAmountAsync(It.IsAny<UserStock>()), Times.Once);
            mockTransactionService.Verify(t => t.RecordTransactionAsync(It.Is<Transaction>(tr => tr.TransactionType == "buy")), Times.Once);
        }

        [Fact]
        public async Task SellStockAsync_StockExistsAndSufficientAmount_ProcessesSale()
        {
            // Arrange
            var userId = 1;
            var ticker = "TST";
            var amountToSell = 5;
            var stock = new Stock { Id = 300, Ticker = ticker };
            var userStock = new UserStock { StockAmount = 10 };

            var mockUserStockRepo = new Mock<IUser_StockRepository>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockTransactionService = new Mock<ITransactionService>();
            var mockPriceService = new Mock<IStockPriceService>();

            mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker)).ReturnsAsync(stock);
            mockUserStockRepo.Setup(r => r.GetStockByUserIdAndStockIdAndStatusAsync(userId, stock.Id, StockStatus.Owned)).ReturnsAsync(userStock);
            mockPriceService.Setup(p => p.GetLatestPriceAsync(stock.Id)).ReturnsAsync(new StockPrice { Close = 50 });

            var service = new PortfolioService(mockUserStockRepo.Object,
                mockStockRepo.Object,
                mockTransactionService.Object,
                mockPriceService.Object,
                NullLogger<PortfolioService>.Instance);

            // Act
            await service.SellStockAsync(userId, ticker, amountToSell);

            // Assert
            mockUserStockRepo.Verify(r => r.DecreaseStockAmountAsync(It.Is<UserStock>(s => s.StockAmount == amountToSell)), Times.Once);
            mockTransactionService.Verify(t => t.RecordTransactionAsync(It.Is<Transaction>(tr => tr.TransactionType == "sell")), Times.Once);
        }

        [Fact]
        public async Task GetStockWithOwnerAsync_StockExistsAndUserOwnsSome_ReturnsStockWithQuantity()
        {
            // Arrange
            var userId = 1;
            var ticker = "TST";
            var stock = new Stock { Id = 400, Ticker = ticker, Name = "Test" };
            var userStock = new UserStock { StockAmount = 7 };

            var mockUserStockRepo = new Mock<IUser_StockRepository>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockTransactionService = new Mock<ITransactionService>();
            var mockPriceService = new Mock<IStockPriceService>();

            mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker)).ReturnsAsync(stock);
            mockUserStockRepo.Setup(r => r.GetStockByUserIdAndStockIdAndStatusAsync(userId, stock.Id, StockStatus.Owned)).ReturnsAsync(userStock);

            var service = new PortfolioService(mockUserStockRepo.Object,
                mockStockRepo.Object,
                mockTransactionService.Object,
                mockPriceService.Object,
                NullLogger<PortfolioService>.Instance
                );

            // Act
            var result = await service.GetStockWithOwnerAsync(userId, ticker);

            // Assert
            Assert.Equal(7, result.QuantityOwned);
        }

    }
}
