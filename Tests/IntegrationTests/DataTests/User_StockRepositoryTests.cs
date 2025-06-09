using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;

namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class User_StockRepositoryTests
    {
        private const string ConnectionString = "server=localhost;port=3306;database=stock_exchangetest;user=root;password=;";
        private User_StockRepository GetRepository() => new User_StockRepository(ConnectionString);

        private int testUserId = 1;
        private int testStockId = 1;

        [Fact]
        public async Task AddStockAsync_InsertsStockCorrectly()
        {
            // Arrange
            var repo = GetRepository();
            var userStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 5
            };

            // Act
            await repo.AddStockAsync(userStock);
            var result = await repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userStock.StockAmount, result.StockAmount);
            Assert.Equal(userStock.StockStatus, result.StockStatus);
        }

        [Fact]
        public async Task IncreaseStockAmountAsync_UpdatesAmount()
        {
            // Arrange
            var repo = GetRepository();
            var initialStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 2
            };
            await repo.AddStockAsync(initialStock);

            var increaseAmount = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 3
            };

            // Act
            await repo.IncreaseStockAmountAsync(increaseAmount);
            var result = await repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result.StockAmount); // 2 + 3
        }

        [Fact]
        public async Task DecreaseStockAmountAsync_UpdatesAmount()
        {
            // Arrange
            var repo = GetRepository();
            var initialStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 5
            };
            await repo.AddStockAsync(initialStock);

            var decreaseAmount = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 2
            };

            // Act
            await repo.DecreaseStockAmountAsync(decreaseAmount);
            var result = await repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.StockAmount); // 5 - 2
        }

        [Fact]
        public async Task GetByUserIdAndStatusAsync_ReturnsMatchingStocks()
        {
            // Arrange
            var repo = GetRepository();
            var userStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 1
            };
            await repo.AddStockAsync(userStock);

            // Act
            var results = await repo.GetByUserIdAndStatusAsync(testUserId, StockStatus.Owned);

            // Assert
            Assert.NotEmpty(results);
            Assert.Contains(results, s => s.StockId == testStockId && s.StockStatus == StockStatus.Owned);
        }

        [Fact]
        public async Task GetStockByUserIdAndStockIdAndStatusAsync_ReturnsCorrectStock()
        {
            // Arrange
            var repo = GetRepository();
            var userStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 1
            };
            await repo.AddStockAsync(userStock);

            // Act
            var result = await repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userStock.StockId, result.StockId);
            Assert.Equal(userStock.UserId, result.UserId);
        }

        [Fact]
        public async Task DeleteStockAsync_RemovesStock()
        {
            // Arrange
            var repo = GetRepository();
            var userStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 10
            };
            await repo.AddStockAsync(userStock);

            // Act
            await repo.DeleteStockAsync(testUserId, testStockId);
            var result = await repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.Null(result);
        }
    }
}
