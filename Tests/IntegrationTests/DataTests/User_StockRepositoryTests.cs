using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;

namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class User_StockRepositoryTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly IUser_StockRepository _repo;

        public User_StockRepositoryTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _repo = _fixture.GetUserStockRepository();
        }

        private int testUserId = 2;
        private int testStockId = 2;

        [Fact]
        public async Task AddStockAsync_InsertsStockCorrectly()
        {
            // Arrange
            var userStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 5
            };

            // Act
            await _repo.AddStockAsync(userStock);
            var result = await _repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userStock.StockAmount, result.StockAmount);
            Assert.Equal(userStock.StockStatus, result.StockStatus);
        }

        [Fact]
        public async Task IncreaseStockAmountAsync_UpdatesAmount()
        {
            // Arrange

            var increaseAmount = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 3
            };

            // Act
            await _repo.IncreaseStockAmountAsync(increaseAmount);
            var result = await _repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(8, result.StockAmount);
        }

        [Fact]
        public async Task DecreaseStockAmountAsync_UpdatesAmount()
        {
            // Arrange

            var decreaseAmount = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 2
            };

            // Act
            await _repo.DecreaseStockAmountAsync(decreaseAmount);
            var result = await _repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(6, result.StockAmount); 
        }

        [Fact]
        public async Task GetByUserIdAndStatusAsync_ReturnsMatchingStocks()
        {
            // Arrange


            // Act
            var results = await _repo.GetByUserIdAndStatusAsync(testUserId, StockStatus.Owned);

            // Assert
            Assert.NotEmpty(results);
            Assert.Contains(results, s => s.StockId == testStockId && s.StockStatus == StockStatus.Owned);
        }

        [Fact]
        public async Task GetStockByUserIdAndStockIdAndStatusAsync_ReturnsCorrectStock()
        {
            // Arrange
          

            // Act
            var result = await _repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task DeleteStockAsync_RemovesStock()
        {
            // Arrange
            var userStock = new UserStock
            {
                UserId = testUserId,
                StockId = testStockId,
                StockStatus = StockStatus.Owned,
                StockAmount = 10
            };
            await _repo.AddStockAsync(userStock);

            // Act
            await _repo.DeleteStockAsync(testUserId, testStockId);
            var result = await _repo.GetStockByUserIdAndStockIdAndStatusAsync(testUserId, testStockId, StockStatus.Owned);

            // Assert
            Assert.Null(result);
        }
    }
}
