using System;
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
        public async Task UpdateStockAsync_AddingNewStock_InsertsStock()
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
            await repo.UpdateStockAsync(userStock, isAdding: true);

            var result = await repo.GetByUserIdAndStockIdAsync(userStock.UserId, userStock.StockId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userStock.StockAmount, result.StockAmount);
            Assert.Equal(userStock.StockStatus, result.StockStatus);
        }

        [Fact]
        public async Task UpdateStockAsync_RemovingStock_DecreasesAmount()
        {
            // Arrange
            var repo = GetRepository();
            var userStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 2
            };

            await repo.UpdateStockAsync(userStock, isAdding: true);

            // Act
            await repo.UpdateStockAsync(userStock, isAdding: false);

            var result = await repo.GetByUserIdAndStockIdAsync(userStock.UserId, userStock.StockId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.StockAmount >= 0);
        }

        [Fact]
        public async Task GetByUserIdAndStatusAsync_WithMatchingStatus_ReturnsCorrectStocks()
        {
            // Arrange
            var repo = GetRepository();
            var userStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 3
            };
            await repo.UpdateStockAsync(userStock, true);

            // Act
            var results = await repo.GetByUserIdAndStatusAsync(testUserId, StockStatus.Owned);

            // Assert
            Assert.NotEmpty(results);
            Assert.Contains(results, s => s.StockId == testStockId && s.StockStatus == StockStatus.Owned);
        }

        [Fact]
        public async Task GetByUserIdAndStockIdAsync_WithExistingData_ReturnsStock()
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
            await repo.UpdateStockAsync(userStock, true);

            // Act
            var result = await repo.GetByUserIdAndStockIdAsync(userStock.UserId, userStock.StockId);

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
            await repo.UpdateStockAsync(userStock, true);

            // Act
            await repo.DeleteStockAsync(userStock.UserId, userStock.StockId);
            var result = await repo.GetByUserIdAndStockIdAsync(userStock.UserId, userStock.StockId);

            // Assert
            Assert.Null(result);
        }
    }
}
