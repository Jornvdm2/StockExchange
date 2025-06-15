using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StockExchange.Business.Domain;
using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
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
        private readonly Mock<IStockPriceService> _mockPriceService;
        private readonly StockService _service;

        public StockServiceTests()
        {
            _mockAlphaClient = new Mock<IAlphaVantageClient>();
            _mockStockRepo = new Mock<IStockRepository>();
            _mockPriceService = new Mock<IStockPriceService>();

            _service = new StockService(
                _mockAlphaClient.Object,
                _mockStockRepo.Object,
                _mockPriceService.Object,
                NullLogger<StockService>.Instance);
        }

        [Fact]
        public async Task SaveStockDataAsync_StockDoesNotExist_AddsStock()
        {
            // Arrange
            string ticker = "AAPL";

            _mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker))
                         .ReturnsAsync((Stock)null);

            _mockAlphaClient.Setup(c => c.GetCompanyNameAsync(ticker))
                           .ReturnsAsync("Apple Inc.");

            _mockStockRepo.Setup(r => r.AddStockAsync(It.IsAny<Stock>()))
                         .Returns(Task.CompletedTask);

            // Act
            await _service.SaveStockDataAsync(ticker);

            // Assert
            _mockStockRepo.Verify(r => r.AddStockAsync(It.IsAny<Stock>()), Times.Once);
            _mockPriceService.Verify(p => p.SaveTimeSeriesAsync(ticker, It.IsAny<int>(), "daily"), Times.Once);
            _mockPriceService.Verify(p => p.SaveTimeSeriesAsync(ticker, It.IsAny<int>(), "weekly"), Times.Once);
            _mockPriceService.Verify(p => p.SaveTimeSeriesAsync(ticker, It.IsAny<int>(), "5min"), Times.Once);
        }

        [Fact]
        public async Task SaveStockDataAsync_StockExists_DoesNotAddStock()
        {
            // Arrange
            string ticker = "AAPL";
            var existingStock = new Stock { Id = 1, Ticker = ticker, Name = "Apple Inc." };

            _mockStockRepo.Setup(r => r.GetStockByTickerAsync(ticker))
                         .ReturnsAsync(existingStock);

            // Act
            await _service.SaveStockDataAsync(ticker);

            // Assert
            _mockStockRepo.Verify(r => r.AddStockAsync(It.IsAny<Stock>()), Times.Never);
            _mockPriceService.Verify(p => p.SaveTimeSeriesAsync(ticker, existingStock.Id, "daily"), Times.Once);
            _mockPriceService.Verify(p => p.SaveTimeSeriesAsync(ticker, existingStock.Id, "weekly"), Times.Once);
            _mockPriceService.Verify(p => p.SaveTimeSeriesAsync(ticker, existingStock.Id, "5min"), Times.Once);
        }

        [Fact]
        public async Task SearchStocksAsync_ReturnsMappedStocks()
        {
            // Arrange
            var query = "Apple";
            var entities = new List<Stock>
            {
                new Stock { Id = 1, Ticker = "AAPL", Name = "Apple Inc." }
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
            var entity = new Stock { Id = 1, Ticker = ticker, Name = "Apple Inc." };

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
                         .ReturnsAsync((Stock)null);

            // Act
            var result = await _service.GetStockByTickerAsync(ticker);

            // Assert
            Assert.Null(result);
        }
    }
}
