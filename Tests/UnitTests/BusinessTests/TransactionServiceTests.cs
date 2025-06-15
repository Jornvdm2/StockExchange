using Moq;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using StockExchange.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Microsoft.Extensions.Logging.Abstractions;

namespace StockExchange.Tests.Services
{
    public class TransactionServiceTests
    {
        [Fact]
        public async Task RecordTransactionAsync_ValidTransaction_CallsRepository()
        {
            // Arrange
            var mockRepo = new Mock<ITransactionRepository>();
            var service = new TransactionService(mockRepo.Object, NullLogger<TransactionService>.Instance);

            var transaction = new Transaction
            {
                UserId = 1,
                StockId = 2,
                TransactionType = "buy",
                Quantity = 10,
                Price = 150.5m,
                TransactionDate = DateTime.UtcNow
            };

            mockRepo.Setup(r => r.AddTransactionAsync(It.IsAny<Transaction>()))
                .Returns(Task.CompletedTask);

            // Act
            await service.RecordTransactionAsync(transaction);

            // Assert
            mockRepo.Verify(r => r.AddTransactionAsync(It.Is<Transaction>(e =>
                e.UserId == transaction.UserId &&
                e.StockId == transaction.StockId &&
                e.TransactionType == transaction.TransactionType &&
                e.Quantity == transaction.Quantity &&
                e.Price == transaction.Price &&
                e.TransactionDate == transaction.TransactionDate
            )), Times.Once);
        }

        [Fact]
        public async Task GetTransactionsForUserStockAsync_TransactionsExist_ReturnsMappedTransactions()
        {
            // Arrange
            var mockRepo = new Mock<ITransactionRepository>();
            var service = new TransactionService(mockRepo.Object, NullLogger<TransactionService>.Instance);

            int userId = 1;
            int stockId = 2;
            var entities = new List<Transaction>
            {
                new Transaction
                {
                    Id = 100,
                    UserId = userId,
                    StockId = stockId,
                    TransactionType = "sell",
                    Quantity = 5,
                    Price = 200.0m,
                    TransactionDate = DateTime.UtcNow
                }
            };

            mockRepo.Setup(r => r.GetTransactionsForUserStockAsync(userId, stockId))
                .ReturnsAsync(entities);

            // Act
            var result = await service.GetTransactionsForUserStockAsync(userId, stockId);

            // Assert
            Assert.Single(result);
            var transaction = result.First();
            Assert.Equal(100, transaction.Id);
            Assert.Equal("sell", transaction.TransactionType);
        }

        [Fact]
        public async Task GetTransactionsForUserStockAsync_NoTransactions_ReturnsEmptyList()
        {
            // Arrange
            var mockRepo = new Mock<ITransactionRepository>();
            var service = new TransactionService(mockRepo.Object, NullLogger<TransactionService>.Instance);

            int userId = 1, stockId = 2;
            mockRepo.Setup(r => r.GetTransactionsForUserStockAsync(userId, stockId))
                .ReturnsAsync(new List<Transaction>());

            // Act
            var result = await service.GetTransactionsForUserStockAsync(userId, stockId);

            // Assert
            Assert.Empty(result);
        }
    }
}

