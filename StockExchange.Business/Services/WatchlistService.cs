using Microsoft.Extensions.Logging;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;

namespace StockExchange.Business.Services
{
    public class WatchlistService
    {
        private readonly IUser_StockRepository _userStockRepository;
        private readonly IStockRepository _stockRepository;
        private readonly ILogger<WatchlistService> _logger;

        public WatchlistService(
            IUser_StockRepository userStockRepository,
            IStockRepository stockRepository,
            ILogger<WatchlistService> logger)
        {
            _userStockRepository = userStockRepository;
            _stockRepository = stockRepository;
            _logger = logger;
        }

        public async Task<Watchlist> GetWatchlistAsync(int userId)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving watchlist for user ID {UserId}", userId);
                throw new InvalidOperationException("Unable to retrieve watchlist at this time.", ex);
            }
        }

        public async Task AddToWatchlistAsync(int userId, int stockId)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding stock ID {StockId} to watchlist for user ID {UserId}", stockId, userId);
                throw new InvalidOperationException("Unable to add stock to watchlist at this time.", ex);
            }
        }

        public async Task RemoveFromWatchlistAsync(int userId, int stockId)
        {
            try
            {
                var existing = await _userStockRepository
                    .GetStockByUserIdAndStockIdAndStatusAsync(userId, stockId, StockStatus.Watched);

                if (existing != null)
                {
                    await _userStockRepository.DeleteStockAsync(userId, stockId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing stock ID {StockId} from watchlist for user ID {UserId}", stockId, userId);
                throw new InvalidOperationException("Unable to remove stock from watchlist at this time.", ex);
            }
        }
    }
}
