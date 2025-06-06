using Moq;
using StockExchange.Business.Domain;
using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using StockExchange.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace StockExchange.Tests.Services
{
    public class StockServiceTests
    {
        [Fact]
        public async Task SaveStockDataAsync_StockDoesNotExist_AddsStock()
        {
            // Arrange
            var mockAlphaClient = new Mock<IAlphaVantageClient>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockPriceRepo = new Mock<IStockPriceRepository>();

            var service = new StockService(
                mockAlphaClient.Object,
                mockStockRepo.Object,
                mockPriceRepo.Object);

            string ticker = "AAPL";

            mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker))
                         .ReturnsAsync((Stock)null);

            mockAlphaClient.Setup(c => c.GetCompanyNameAsync(ticker))
                           .ReturnsAsync("Apple Inc.");

            mockStockRepo.Setup(r => r.AddStockAsync(It.IsAny<Stock>()))
                         .Returns(Task.CompletedTask);

            // Act
            await service.SaveStockDataAsync(ticker);

            // Assert
            mockStockRepo.Verify(r => r.AddStockAsync(It.IsAny<Stock>()), Times.Once);
        }

        [Fact]
        public async Task SaveTimeSeriesAsync_DailyInterval_SavesPrices()
        {
            // Arrange
            var mockAlphaClient = new Mock<IAlphaVantageClient>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockPriceRepo = new Mock<IStockPriceRepository>();

            var service = new StockService(
                mockAlphaClient.Object,
                mockStockRepo.Object,
                mockPriceRepo.Object);

            string symbol = "AAPL";
            int stockId = 1;
            var timeSeries = new Dictionary<string, StockPriceData>
            {
                ["2024-05-27"] = new StockPriceData
                {
                    Open = 100,
                    High = 110,
                    Low = 90,
                    Close = 105,
                    Volume = 100000
                }
            };

            mockAlphaClient.Setup(c => c.GetDailyStockDataAsync(symbol))
                           .ReturnsAsync(new ApiResponse { TimeSeriesDaily = timeSeries });

            mockPriceRepo.Setup(r => r.AddStockPriceAsync(It.IsAny<StockPrice>()))
                         .Returns(Task.CompletedTask);

            // Act
            await service.SaveTimeSeriesAsync(symbol, stockId, "daily");

            // Assert
            mockPriceRepo.Verify(r => r.AddStockPriceAsync(It.IsAny<StockPrice>()), Times.Once);
        }

        [Fact]
        public async Task SaveTimeSeriesAsync_InvalidInterval_DoesNotThrow()
        {
            // Arrange
            var mockAlphaClient = new Mock<IAlphaVantageClient>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockPriceRepo = new Mock<IStockPriceRepository>();

            var service = new StockService(
                mockAlphaClient.Object,
                mockStockRepo.Object,
                mockPriceRepo.Object);

            string symbol = "AAPL";
            int stockId = 1;

            // Act
            var exception = await Record.ExceptionAsync(() =>
                service.SaveTimeSeriesAsync(symbol, stockId, "invalidInterval"));

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public async Task SearchStocksAsync_ReturnsMappedStocks()
        {
            // Arrange
            var mockAlphaClient = new Mock<IAlphaVantageClient>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockPriceRepo = new Mock<IStockPriceRepository>();

            var service = new StockService(
                mockAlphaClient.Object,
                mockStockRepo.Object,
                mockPriceRepo.Object);

            var query = "Apple";
            var entities = new List<Stock>
            {
                new Stock { Id = 1, Ticker = "AAPL", Name = "Apple Inc." }
            };

            mockStockRepo.Setup(r => r.SearchStocksAsync(query))
                         .ReturnsAsync(entities);

            // Act
            var result = await service.SearchStocksAsync(query);

            // Assert
            var stock = result.First();
            Assert.Equal("AAPL", stock.Ticker);
            Assert.Equal("Apple Inc.", stock.Name);
        }

        [Fact]
        public async Task GetStockByTickerAsync_ExistingTicker_ReturnsStock()
        {
            // Arrange
            var mockAlphaClient = new Mock<IAlphaVantageClient>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockPriceRepo = new Mock<IStockPriceRepository>();

            var service = new StockService(
                mockAlphaClient.Object,
                mockStockRepo.Object,
                mockPriceRepo.Object);

            string ticker = "AAPL";
            var entity = new Stock { Id = 1, Ticker = ticker, Name = "Apple Inc." };

            mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker))
                         .ReturnsAsync(entity);

            // Act
            var result = await service.GetStockByTickerAsync(ticker);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(entity.Id, result.Id);
            Assert.Equal(entity.Ticker, result.Ticker);
        }

        [Fact]
        public async Task GetStockByTickerAsync_UnknownTicker_ReturnsNull()
        {
            // Arrange
            var mockAlphaClient = new Mock<IAlphaVantageClient>();
            var mockStockRepo = new Mock<IStockRepository>();
            var mockPriceRepo = new Mock<IStockPriceRepository>();

            var service = new StockService(
                mockAlphaClient.Object,
                mockStockRepo.Object,
                mockPriceRepo.Object);

            string ticker = "XXXX";

            mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker))
                         .ReturnsAsync((Stock)null);

            // Act
            var result = await service.GetStockByTickerAsync(ticker);

            // Assert
            Assert.Null(result);
        }
    }
}

