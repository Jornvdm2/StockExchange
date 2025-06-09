using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StockExchange.Business.Services
{
    public class WatchlistService
    {
        private readonly IUser_StockRepository _userStockRepository;
        private readonly IStockRepository _stockRepository;

        public WatchlistService(IUser_StockRepository userStockRepository, IStockRepository stockRepository)
        {
            _userStockRepository = userStockRepository;
            _stockRepository = stockRepository;
        }

        public async Task<Watchlist> GetWatchlistAsync(int userId)
        {
            var watchedUserStocks = await _userStockRepository.GetByUserIdAndStatusAsync(userId, StockStatus.Watched);

            var watchedStocks = new List<WatchedStock>();

            foreach (var userStock in watchedUserStocks)
            {
                var stock = await _stockRepository.GetStockByIdAsync(userStock.StockId);
                if (stock != null)
                {
                    watchedStocks.Add(new WatchedStock
                    {
                        StockId = userStock.StockId,
                        StockName = stock.Name,
                        Ticker = stock.Ticker
                    });
                }
            }

            return new Watchlist
            {
                UserId = userId,
                Stocks = watchedStocks
            };
        }

        public async Task AddToWatchlistAsync(int userId, int stockId)
        {
            var existing = await _userStockRepository.GetStockByUserIdAndStockIdAndStatusAsync(userId, stockId, StockStatus.Watched);

            if (existing == null)
            {
                var watchStock = new UserStock
                {
                    UserId = userId,
                    StockId = stockId,
                    StockStatus = StockStatus.Watched,
                    StockAmount = null
                };

                await _userStockRepository.AddStockAsync(watchStock);
            }
        }

        public async Task RemoveFromWatchlistAsync(int userId, int stockId)
        {
            var existing = await _userStockRepository.GetStockByUserIdAndStockIdAndStatusAsync(userId, stockId, StockStatus.Watched);
            if (existing != null)
            {
                await _userStockRepository.DeleteStockAsync(userId, stockId);
            }
        }
    }
}
