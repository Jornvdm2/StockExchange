using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;

namespace StockExchange.Presentation.Controllers
{
    public class WatchlistController : Controller
    {
        private readonly WatchlistService _watchlistService;
        private readonly ILogger<WatchlistController> _logger;

        public WatchlistController(WatchlistService watchlistService, ILogger<WatchlistController> logger)
        {
            _watchlistService = watchlistService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                var watchlist = await _watchlistService.GetWatchlistAsync(userId.Value);
                return View(watchlist);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading watchlist for user.");
                ModelState.AddModelError("", "An error occurred while loading your watchlist.");
                return View(new Watchlist()); 
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(int stockId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                await _watchlistService.AddToWatchlistAsync(userId.Value, stockId);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding stock {StockId} to watchlist.", stockId);
                ModelState.AddModelError("", "Failed to add the stock to your watchlist.");
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int stockId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                await _watchlistService.RemoveFromWatchlistAsync(userId.Value, stockId);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing stock {StockId} from watchlist.", stockId);
                ModelState.AddModelError("", "Failed to remove the stock from your watchlist.");
                return View();
            }
        }
    }
}
