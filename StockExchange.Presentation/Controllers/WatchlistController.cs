using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StockExchange.Business.Services;
using StockExchange.Presentation.Models;
using System;
using System.Threading.Tasks;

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
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");

                if (userId == null || userId == 0)
                {
                    return RedirectToAction("Login", "User");
                }

                var watchlist = await _watchlistService.GetWatchlistAsync(userId.Value);
                return View(watchlist);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading watchlist for user.");
                return View("Error", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(int stockId)
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");

                if (userId == null || userId == 0)
                {
                    return RedirectToAction("Login", "User");
                }

                await _watchlistService.AddToWatchlistAsync(userId.Value, stockId);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding stock {StockId} to watchlist.", stockId);
                return View("Error", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int stockId)
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");

                if (userId == null || userId == 0)
                {
                    return RedirectToAction("Login", "User");
                }

                await _watchlistService.RemoveFromWatchlistAsync(userId.Value, stockId);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing stock {StockId} from watchlist.", stockId);
                return View("Error", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
            }
        }
    }
}
