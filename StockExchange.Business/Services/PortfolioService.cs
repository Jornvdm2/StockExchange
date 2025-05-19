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
        public async Task<bool> BuyStockAsync(int userId, int stockId, int quantity)
        {
           
                var userStock = new User_StockEntity
                {
                    UserId = userId,
                    StockId = stockId,
                    StockStatus = StockStatus.Owned, 
                    StockAmount = quantity
                };

                await _userStockRepository.AddStockAsync(userStock);
            

            return true; 
        }

    }
}


