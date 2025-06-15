using Microsoft.Extensions.Logging;
using StockExchange.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Domain
    {
        public class PortfolioService
        {
        private readonly IUser_StockRepository _userStockRepository;
        private readonly IStockRepository _stockRepository;
        private readonly ITransactionService _transactionService;
        private readonly IStockPriceService _stockPriceService;
        private readonly ILogger<PortfolioService> _logger;

        public PortfolioService(
            IUser_StockRepository userStockRepository,
            IStockRepository stockRepository,
            ITransactionService transactionService,
            IStockPriceService stockPriceService,
            ILogger<PortfolioService> logger)
        {
            _userStockRepository = userStockRepository;
            _stockRepository = stockRepository;
            _transactionService = transactionService;
            _stockPriceService = stockPriceService;
            _logger = logger;
        }
        public async Task<Portfolio> GetPortfolioAsync(int userId)
        {
            try
            {
                var userStocks = await _userStockRepository.GetByUserIdAndStatusAsync(userId, StockStatus.Owned);
                var holdings = new List<StockHolding>();

                foreach (var userStock in userStocks)
                {
                    var stock = await _stockRepository.GetStockByIdAsync(userStock.StockId);
                    if (stock == null)
                    {
                        throw new InvalidOperationException($"Stock with ID {userStock.StockId} not found for user {userId}.");
                    }

                    holdings.Add(new StockHolding
                    {
                        StockId = userStock.StockId,
                        StockName = stock.Name,
                        Ticker = stock.Ticker,
                        Quantity = userStock.StockAmount ?? 0
                    });
                }

                return new Portfolio
                {
                    UserId = userId,
                    Holdings = holdings
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving portfolio for user ID {UserId}", userId);
                throw new InvalidOperationException("Unable to retrieve portfolio at this time. Please try again later.", ex);
            }
        }

        public async Task<bool> BuyStockAsync(int userId, string ticker, int quantity)
        {
            try
            {
                var stock = await _stockRepository.GetStockByTickerAsync(ticker);
                if (stock == null)
                {
                    return false;
                }

                var existingStock = await _userStockRepository.GetStockByUserIdAndStockIdAndStatusAsync(userId, stock.Id, StockStatus.Owned);

                if (existingStock != null)
                {
                    existingStock.StockAmount = (existingStock.StockAmount ?? 0) + quantity;
                    existingStock.StockStatus = StockStatus.Owned;
                    await _userStockRepository.IncreaseStockAmountAsync(existingStock);
                }
                else
                {
                    var newStock = new UserStock
                    {
                        UserId = userId,
                        StockId = stock.Id,
                        StockStatus = StockStatus.Owned,
                        StockAmount = quantity
                    };

                    await _userStockRepository.AddStockAsync(newStock);
                }

                var priceInfo = await _stockPriceService.GetLatestPriceAsync(stock.Id);

                var transaction = new Transaction
                {
                    UserId = userId,
                    StockId = stock.Id,
                    TransactionType = "buy",
                    Quantity = quantity,
                    Price = priceInfo?.Close ?? 0,
                    TransactionDate = DateTime.UtcNow
                };

                await _transactionService.RecordTransactionAsync(transaction);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while buying stock {Ticker} for user ID {UserId}", ticker, userId);
                throw new InvalidOperationException("Failed to buy stock. Please try again later.", ex);
            }
        }

        public async Task SellStockAsync(int userId, string ticker, int quantity)
        {
            try
            {
                var stock = await _stockRepository.GetStockByTickerAsync(ticker);
                if (stock == null)
                {
                    throw new InvalidOperationException("Invalid stock ticker.");
                }

                var userStock = await _userStockRepository.GetStockByUserIdAndStockIdAndStatusAsync(userId, stock.Id, StockStatus.Owned);
                if (userStock == null || (userStock.StockAmount ?? 0) <= 0)
                {
                    throw new InvalidOperationException("User does not own this stock or has no shares.");
                }

                int amountToSell = Math.Min(quantity, userStock.StockAmount ?? 0);

                var updatedStock = new UserStock
                {
                    UserId = userId,
                    StockId = stock.Id,
                    StockAmount = amountToSell,
                    StockStatus = StockStatus.Owned
                };

                await _userStockRepository.DecreaseStockAmountAsync(updatedStock);

                var updated = await _userStockRepository.GetStockByUserIdAndStockIdAndStatusAsync(userId, stock.Id, StockStatus.Owned);
                if ((updated?.StockAmount ?? 0) <= 0)
                {
                    await _userStockRepository.DeleteStockAsync(userId, stock.Id);
                }

                var priceInfo = await _stockPriceService.GetLatestPriceAsync(stock.Id);

                var transaction = new Transaction
                {
                    UserId = userId,
                    StockId = stock.Id,
                    TransactionType = "sell",
                    Quantity = amountToSell,
                    Price = priceInfo?.Close ?? 0,
                    TransactionDate = DateTime.UtcNow
                };

                await _transactionService.RecordTransactionAsync(transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while selling stock {Ticker} for user ID {UserId}", ticker, userId);
                throw new InvalidOperationException("Failed to sell stock. Please try again later.", ex);
            }
        }

        public async Task<Stock> GetStockWithOwnerAsync(int? userId, string ticker)
        {
            try
            {
                var stock = await _stockRepository.GetStockByTickerAsync(ticker);
                if (stock == null)
                {
                    return null;
                }

                int quantity = 0;
                if (userId.HasValue)
                {
                    var userStock = await _userStockRepository.GetStockByUserIdAndStockIdAndStatusAsync(userId.Value, stock.Id, StockStatus.Owned);
                    quantity = userStock?.StockAmount ?? 0;
                }

                return new Stock
                {
                    Id = stock.Id,
                    Name = stock.Name,
                    Ticker = stock.Ticker,
                    QuantityOwned = quantity
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stock info for {Ticker} and user ID {UserId}", ticker, userId);
                throw new InvalidOperationException("Failed to retrieve stock information.", ex);
            }
        }

    }
}


