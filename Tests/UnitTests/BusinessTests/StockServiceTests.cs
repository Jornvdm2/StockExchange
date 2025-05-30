using Moq;
using StockExchange.Business.Domain;
using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace StockExchange.Tests.Services
{
    public class StockServiceTests
    {
        private readonly Mock<IAlphaVantageClient> _mockAlphaClient;
        private readonly Mock<IStockRepository> _mockStockRepo;
        private readonly Mock<IStockPriceRepository> _mockPriceRepo;
        private readonly StockService _service;

        public StockServiceTests()
        {
            _mockAlphaClient = new Mock<IAlphaVantageClient>();
            _mockStockRepo = new Mock<IStockRepository>();
            _mockPriceRepo = new Mock<IStockPriceRepository>();

            _service = new StockService(
                _mockAlphaClient.Object,
                _mockStockRepo.Object,
                _mockPriceRepo.Object
            );
        }

        [Fact]
        public async Task SaveStockDataAsync_StockDoesNotExist_AddsStock()
        {
            // Arrange
            string ticker = "AAPL";
            var stockEntity = new StockEntity { Id = 1, Ticker = ticker, Name = "Apple Inc." };

            _mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker))
                          .ReturnsAsync((StockEntity)null);
            _mockAlphaClient.Setup(c => c.GetCompanyNameAsync(ticker))
                            .ReturnsAsync("Apple Inc.");
            _mockStockRepo.Setup(r => r.AddStockAsync(It.IsAny<StockEntity>()))
                          .Returns(Task.CompletedTask);

            // Act
            await _service.SaveStockDataAsync(ticker);

            // Assert
            _mockStockRepo.Verify(r => r.AddStockAsync(It.IsAny<StockEntity>()), Times.Once);
        }

        [Fact]
        public async Task SaveTimeSeriesAsync_DailyInterval_SavesPrices()
        {
            // Arrange
            var symbol = "AAPL";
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

            _mockAlphaClient.Setup(c => c.GetDailyStockDataAsync(symbol))
                               .ReturnsAsync(new ApiResponse { TimeSeriesDaily = timeSeries });

            _mockPriceRepo.Setup(r => r.AddStockPriceAsync(It.IsAny<StockPriceEntity>()))
                          .Returns(Task.CompletedTask);

            // Act
            await _service.SaveTimeSeriesAsync(symbol, stockId, "daily");

            // Assert
            _mockPriceRepo.Verify(r => r.AddStockPriceAsync(It.IsAny<StockPriceEntity>()), Times.Once);
        }

        [Fact]
        public async Task SaveTimeSeriesAsync_InvalidInterval_DoesNotThrow()
        {
            // Arrange
            string symbol = "AAPL";
            int stockId = 1;

            // Act
            var exception = await Record.ExceptionAsync(() =>
                _service.SaveTimeSeriesAsync(symbol, stockId, "invalidInterval"));

            // Assert
            Assert.Null(exception); // should not throw
        }

        [Fact]
        public async Task SearchStocksAsync_ReturnsMappedStocks()
        {
            // Arrange
            var query = "Apple";
            var entities = new List<StockEntity>
            {
                new StockEntity { Id = 1, Ticker = "AAPL", Name = "Apple Inc." }
            };

            _mockStockRepo.Setup(r => r.SearchStocksAsync(query))
                          .ReturnsAsync(entities);

            // Act
            var result = await _service.SearchStocksAsync(query);

            // Assert
            var stock = result.First();
            Assert.Equal("AAPL", stock.Ticker);
            Assert.Equal("Apple Inc.", stock.Name);
        }

        [Fact]
        public async Task GetStockByTickerAsync_ExistingTicker_ReturnsStock()
        {
            // Arrange
            string ticker = "AAPL";
            var entity = new StockEntity { Id = 1, Ticker = ticker, Name = "Apple Inc." };

            _mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker))
                          .ReturnsAsync(entity);

            // Act
            var result = await _service.GetStockByTickerAsync(ticker);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(entity.Id, result.Id);
            Assert.Equal(entity.Ticker, result.Ticker);
        }

        [Fact]
        public async Task GetStockByTickerAsync_UnknownTicker_ReturnsNull()
        {
            // Arrange
            string ticker = "XXXX";
            _mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker))
                          .ReturnsAsync((StockEntity)null);

            // Act
            var result = await _service.GetStockByTickerAsync(ticker);

            // Assert
            Assert.Null(result);
        }
    }
}
