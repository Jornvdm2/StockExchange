using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;

namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class TransactionRepositoryTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly ITransactionRepository _repo;

        public TransactionRepositoryTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _repo = _fixture.GetTransactionRepository();
        }

        [Fact]
        public async Task AddTransactionAsync_WithValidTransaction_AddsSuccessfully()
        {
            // Arrange
            var transaction = new Transaction
            {
                UserId = 1,
                StockId = 1,
                TransactionType = "buy",
                Quantity = 10,
                Price = 100.00m,
                TransactionDate = DateTime.UtcNow
            };

            // Act
            await _repo.AddTransactionAsync(transaction);

            // Assert
            var transactions = await _repo.GetTransactionsForUserStockAsync(1, 1);
            Assert.Contains(transactions, t =>
                t.TransactionType == transaction.TransactionType &&
                t.Quantity == transaction.Quantity &&
                t.Price == transaction.Price &&
                Math.Abs((t.TransactionDate - transaction.TransactionDate).TotalSeconds) < 5);
        }

        [Fact]
        public async Task GetTransactionsForUserStockAsync_WithExistingData_ReturnsTransactions()
        {
            // Arrange
            int userId = 1;
            int stockId = 1;

            // Act
            var transactions = await _repo.GetTransactionsForUserStockAsync(userId, stockId);

            // Assert
            Assert.NotNull(transactions);
            Assert.All(transactions, t =>
            {
                Assert.Equal(userId, t.UserId);
                Assert.Equal(stockId, t.StockId);
            });
        }

        [Fact]
        public async Task GetTransactionsForUserStockAsync_WithNoData_ReturnsEmptyList()
        {
            // Arrange
            int fakeUserId = -999;
            int fakeStockId = -999;

            // Act
            var transactions = await _repo.GetTransactionsForUserStockAsync(fakeUserId, fakeStockId);

            // Assert
            Assert.NotNull(transactions);
            Assert.Empty(transactions);
        }
    }
}
