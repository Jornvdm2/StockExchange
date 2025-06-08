using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using StockExchange.Data.Repositories;
using StockExchange.Business.Domain;

namespace StockExchange.Tests.IntegrationTests.DataTests
{
    public class TransactionRepositoryTests
    {
        private const string ConnectionString = "server=localhost;port=3306;database=stock_exchangetest;user=root;password=;";

        private TransactionRepository GetRepository()
        {
            return new TransactionRepository(ConnectionString);
        }

        [Fact]
        public async Task AddTransactionAsync_WithValidTransaction_AddsSuccessfully()
        {
            // Arrange
            var repo = GetRepository();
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
            await repo.AddTransactionAsync(transaction);

            // Assert
            var transactions = await repo.GetTransactionsForUserStockAsync(1, 1);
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
            var repo = GetRepository();
            int userId = 1;
            int stockId = 1;

            // Act
            var transactions = await repo.GetTransactionsForUserStockAsync(userId, stockId);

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
            var repo = GetRepository();
            int fakeUserId = -999;
            int fakeStockId = -999;

            // Act
            var transactions = await repo.GetTransactionsForUserStockAsync(fakeUserId, fakeStockId);

            // Assert
            Assert.NotNull(transactions);
            Assert.Empty(transactions);
        }
    }
}
