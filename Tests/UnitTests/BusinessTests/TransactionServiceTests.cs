using Moq;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace StockExchange.Tests.Services
{
    public class TransactionServiceTests
    {
        private readonly Mock<ITransactionRepository> _mockTransactionRepo;
        private readonly TransactionService _service;

        public TransactionServiceTests()
        {
            _mockTransactionRepo = new Mock<ITransactionRepository>();
            _service = new TransactionService(_mockTransactionRepo.Object);
        }

        [Fact]
        public async Task RecordTransactionAsync_ValidTransaction_CallsRepository()
        {
            // Arrange
            var transaction = new Transaction
            {
                UserId = 1,
                StockId = 2,
                TransactionType = "buy",
                Quantity = 10,
                Price = 150.5m,
                TransactionDate = DateTime.UtcNow
            };

            _mockTransactionRepo.Setup(r => r.AddTransactionAsync(It.IsAny<TransactionEntity>()))
                .Returns(Task.CompletedTask);

            // Act
            await _service.RecordTransactionAsync(transaction);

            // Assert
            _mockTransactionRepo.Verify(r => r.AddTransactionAsync(It.Is<TransactionEntity>(
                e => e.UserId == transaction.UserId &&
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
            int userId = 1;
            int stockId = 2;
            var entities = new List<TransactionEntity>
            {
                new TransactionEntity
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

            _mockTransactionRepo.Setup(r => r.GetTransactionsForUserStockAsync(userId, stockId))
                .ReturnsAsync(entities);

            // Act
            var result = await _service.GetTransactionsForUserStockAsync(userId, stockId);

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
            int userId = 1, stockId = 2;
            _mockTransactionRepo.Setup(r => r.GetTransactionsForUserStockAsync(userId, stockId))
                .ReturnsAsync(new List<TransactionEntity>());

            // Act
            var result = await _service.GetTransactionsForUserStockAsync(userId, stockId);

            // Assert
            Assert.Empty(result);
        }
    }
}
