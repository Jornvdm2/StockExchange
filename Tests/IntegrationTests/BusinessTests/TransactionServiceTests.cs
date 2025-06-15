using Microsoft.Extensions.Logging.Abstractions;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace StockExchange.Tests.IntegrationTests.BusinessTests
{
    public class TransactionServiceTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly TransactionService _transactionService;
        private readonly TestDatabaseFixture _fixture;

        public TransactionServiceTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;

            _transactionService = new TransactionService(
                _fixture.GetTransactionRepository(),
                NullLogger<TransactionService>.Instance
            );
        }

        [Fact]
        public async Task RecordTransactionAsync_AddsNewTransaction()
        {
            // Arrange
            var transaction = new Transaction
            {
                UserId = 1,
                StockId = 1, 
                TransactionType = "buy",
                Quantity = 10,
                Price = 100.50m,
                TransactionDate = DateTime.UtcNow
            };

            // Act
            await _transactionService.RecordTransactionAsync(transaction);

            // Assert
            var transactions = await _transactionService.GetTransactionsForUserStockAsync(transaction.UserId, transaction.StockId);
            Assert.NotNull(transactions);
            Assert.Contains(transactions, t =>
                t.UserId == transaction.UserId &&
                t.StockId == transaction.StockId &&
                t.TransactionType == transaction.TransactionType &&
                t.Quantity == transaction.Quantity &&
                t.Price == transaction.Price);
        }

        [Fact]
        public async Task GetTransactionsForUserStockAsync_ReturnsTransactions()
        {
            // Arrange
            int userId = 1;
            int stockId = 1; 

            var transaction = new Transaction
            {
                UserId = userId,
                StockId = stockId,
                TransactionType = "Sell",
                Quantity = 5,
                Price = 120.75m,
                TransactionDate = DateTime.UtcNow
            };

            await _transactionService.RecordTransactionAsync(transaction);

            // Act
            var transactions = await _transactionService.GetTransactionsForUserStockAsync(userId, stockId);

            // Assert
            Assert.NotNull(transactions);
            Assert.NotEmpty(transactions);
            Assert.All(transactions, t => Assert.Equal(userId, t.UserId));
            Assert.All(transactions, t => Assert.Equal(stockId, t.StockId));
        }

        [Fact]
        public async Task GetTransactionsForUserStockAsync_WithNoTransactions_ReturnsEmptyList()
        {
            // Arrange
            int userId = -1;
            int stockId = -1;

            // Act
            var transactions = await _transactionService.GetTransactionsForUserStockAsync(userId, stockId);

            // Assert
            Assert.NotNull(transactions);
            Assert.Empty(transactions);
        }
    }
}
