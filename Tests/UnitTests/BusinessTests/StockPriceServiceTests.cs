using Moq;
using StockExchange.Business.Services;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Business.ExternalApi;
using Microsoft.Extensions.Logging.Abstractions;

namespace StockExchange.Tests.Services
{
    public class StockPriceServiceTests
    {
        private readonly Mock<IStockPriceRepository> _mockRepo;
        private readonly Mock<IAlphaVantageClient> _mockAlphaClient;
        private readonly StockPriceService _service;

        public StockPriceServiceTests()
        {
            _mockRepo = new Mock<IStockPriceRepository>();
            _mockAlphaClient = new Mock<IAlphaVantageClient>();
            _service = new StockPriceService(_mockRepo.Object, _mockAlphaClient.Object, NullLogger<StockPriceService>.Instance);
        }

        [Fact]
        public async Task GetLatestPriceAsync_ValidStockId_ReturnsStockPrice()
        {
            // Arrange
            int stockId = 1;
            var now = DateTime.Now;

            var stockPriceEntity = new StockPrice
            {
                Id = 10,
                StockId = stockId,
                Timestamp = now,
                Open = 100,
                High = 110,
                Low = 95,
                Close = 105,
                Volume = 100000,
                Interval = "1d"
            };

            _mockRepo.Setup(r => r.GetLatestPriceForStockAsync(stockId, It.IsAny<DateTime>()))
                    .ReturnsAsync(stockPriceEntity);

            // Act
            var result = await _service.GetLatestPriceAsync(stockId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(stockPriceEntity.Id, result.Id);
            Assert.Equal(stockPriceEntity.StockId, result.StockId);
            Assert.Equal(stockPriceEntity.Close, result.Close);
        }

        [Fact]
        public async Task GetLatestPriceAsync_NoPriceFound_ReturnsNull()
        {
            // Arrange
            int stockId = 1;

            _mockRepo.Setup(r => r.GetLatestPriceForStockAsync(stockId, It.IsAny<DateTime>()))
                    .ReturnsAsync((StockPrice)null);

            // Act
            var result = await _service.GetLatestPriceAsync(stockId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task SaveTimeSeriesAsync_DailyInterval_SavesPrices()
        {
            // Arrange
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

            _mockAlphaClient.Setup(c => c.GetDailyStockDataAsync(symbol))
                           .ReturnsAsync(new ApiResponse { TimeSeriesDaily = timeSeries });

            _mockRepo.Setup(r => r.AddStockPriceAsync(It.IsAny<StockPrice>()))
                     .Returns(Task.CompletedTask);

            // Act
            await _service.SaveTimeSeriesAsync(symbol, stockId, "daily");

            // Assert
            _mockRepo.Verify(r => r.AddStockPriceAsync(It.Is<StockPrice>(p =>
                p.StockId == stockId &&
                p.Close == 105 &&
                p.Interval == "daily")), Times.Once);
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
            Assert.Null(exception);
        }

        [Fact]
        public async Task GetHistoricalPricesAsync_ReturnsPrices()
        {
            // Arrange
            int stockId = 1;
            string range = "1mo";
            var prices = new List<StockPrice>
            {
                new StockPrice { Id = 1, StockId = stockId, Close = 100, Timestamp = DateTime.Now.AddDays(-1) },
                new StockPrice { Id = 2, StockId = stockId, Close = 105, Timestamp = DateTime.Now }
            };

            _mockRepo.Setup(r => r.GetStockPriceDataForRangeAsync(stockId, range))
                    .ReturnsAsync(prices);

            // Act
            var result = await _service.GetHistoricalPricesAsync(stockId, range);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal(105, result[1].Close);
        }
    }
}