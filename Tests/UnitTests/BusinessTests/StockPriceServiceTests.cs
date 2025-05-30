using Moq;
using StockExchange.Business.Services;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using StockExchange.Business.Domain;
using System;
using System.Threading.Tasks;
using Xunit;

namespace StockExchange.Tests.Services
{
    public class StockPriceServiceTests
    {
        [Fact]
        public async Task GetLatestPriceAsync_ValidStockId_ReturnsStockPrice()
        {
            // Arrange
            int stockId = 1;
            var now = DateTime.Now;

            var stockPriceEntity = new StockPriceEntity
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

            var mockRepo = new Mock<IStockPriceRepository>();
            mockRepo.Setup(r => r.GetLatestPriceForStockAsync(stockId, It.IsAny<DateTime>()))
                    .ReturnsAsync(stockPriceEntity);

            var service = new StockPriceService(mockRepo.Object);

            // Act
            var result = await service.GetLatestPriceAsync(stockId);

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

            var mockRepo = new Mock<IStockPriceRepository>();
            mockRepo.Setup(r => r.GetLatestPriceForStockAsync(stockId, It.IsAny<DateTime>()))
                    .ReturnsAsync((StockPriceEntity)null);

            var service = new StockPriceService(mockRepo.Object);

            // Act
            var result = await service.GetLatestPriceAsync(stockId);

            // Assert
            Assert.Null(result);
        }
    }
}

