using StockExchange.Business.Domain;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using StockExchange.Data.Repositories;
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

         public PortfolioService(IUser_StockRepository userStockRepository, IStockRepository stockRepository)
        {
            _userStockRepository = userStockRepository;
            _stockRepository = stockRepository;
        }

        public async Task<Portfolio> GetPortfolioAsync(int userId)
        {
            var userStocks = await _userStockRepository.GetByUserIdAndStatusAsync(userId, StockStatus.Owned);

            var holdings = new List<StockHolding>();

            foreach (var userStock in userStocks)
            {
                var stock = await _stockRepository.GetStockByIdAsync(userStock.StockId);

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
        public async Task<bool> BuyStockAsync(int userId, string ticker, int quantity)
        {
            var stock = await _stockRepository.GetStockByTickerAsync(ticker);
          
            var userStock = new User_StockEntity
            {
                UserId = userId,
                StockId = stock.Id, 
                StockStatus = StockStatus.Owned,
                StockAmount = quantity
            };

            await _userStockRepository.UpdateStockAsync(userStock, isAdding: true);

            return true;
        }

        public async Task SellStockAsync(int userId, string ticker, int amount)
        {
            var stock = await _stockRepository.GetStockByTickerAsync(ticker);
            if (stock == null)
                throw new InvalidOperationException("Invalid stock ticker.");

            var userStock = await _userStockRepository.GetByUserIdAndStockIdAsync(userId, stock.Id);

            int amountToSell = Math.Min(amount, userStock.StockAmount ?? 0);

            var updatedStock = new User_StockEntity
            {
                UserId = userId,
                StockId = stock.Id,
                StockAmount = amountToSell,
                StockStatus = StockStatus.Owned
            };

            await _userStockRepository.UpdateStockAsync(updatedStock, isAdding: false);

            var updated = await _userStockRepository.GetByUserIdAndStockIdAsync(userId, stock.Id);
            if ((updated?.StockAmount ?? 0) <= 0)
            {
                await _userStockRepository.DeleteStockAsync(userId, stock.Id);
            }
        }
        public async Task<Stock> GetStockWithOwnerAsync(int? userId, string ticker)
        {
            var stock = await _stockRepository.GetStockByTickerAsync(ticker);
            if (stock == null)
                return null;

            int quantity = 0;
            if (userId.HasValue)
            {
                var userStock = await _userStockRepository.GetByUserIdAndStockIdAsync(userId.Value, stock.Id);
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

    }
}


