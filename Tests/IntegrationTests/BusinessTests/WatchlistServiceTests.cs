using StockExchange.Business.Services;
using StockExchange.Tests.IntegrationTests;
using Xunit;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging.Abstractions;

namespace StockExchange.Tests.IntegrationTests.BusinessTests
{
    public class WatchlistServiceTests : IClassFixture<TestDatabaseFixture>
    {
        private readonly WatchlistService _watchlistService;
        private readonly TestDatabaseFixture _fixture;

        public WatchlistServiceTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;

            _watchlistService = new WatchlistService(
                _fixture.GetUserStockRepository(),
                _fixture.GetStockRepository(),
                NullLogger<WatchlistService>.Instance
            );
        }

        [Fact]
        public async Task AddToWatchlistAsync_AddsStockToUserWatchlist()
        {
            // Arrange
            int userId = 2;
            int stockId = 2;

            // Act
            await _watchlistService.AddToWatchlistAsync(userId, stockId);
            var watchlist = await _watchlistService.GetWatchlistAsync(userId);

            // Assert
            Assert.NotNull(watchlist);
        }

        [Fact]
        public async Task RemoveFromWatchlistAsync_RemovesStockFromUserWatchlist()
        {
            // Arrange
            int userId = 2;
            int stockId = 2;

            await _watchlistService.AddToWatchlistAsync(userId, stockId);

            // Act
            await _watchlistService.RemoveFromWatchlistAsync(userId, stockId);
            var watchlist = await _watchlistService.GetWatchlistAsync(userId);

            // Assert
            Assert.DoesNotContain(watchlist.Stocks, s => s.StockId == stockId);
        }

        [Fact]
        public async Task GetWatchlistAsync_ReturnsEmptyList_WhenNoWatchedStocks()
        {
            // Arrange
            int userId = 2;

            // Act
            var watchlist = await _watchlistService.GetWatchlistAsync(userId);

            // Assert
            Assert.NotNull(watchlist);
            Assert.Equal(userId, watchlist.UserId);
            Assert.Empty(watchlist.Stocks);
        }
    }
}
