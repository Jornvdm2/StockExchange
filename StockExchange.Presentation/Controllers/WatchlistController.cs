using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Services;
using StockExchange.Presentation.Models;
using System.Threading.Tasks;

namespace StockExchange.Presentation.Controllers
{
    public class WatchlistController : Controller
    {
        private readonly WatchlistService _watchlistService;

        public WatchlistController(WatchlistService watchlistService)
        {
            _watchlistService = watchlistService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            var watchlist = await _watchlistService.GetWatchlistAsync(userId.Value);
            return View(watchlist);  
        }

        [HttpPost]
        public async Task<IActionResult> Add(int stockId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            await _watchlistService.AddToWatchlistAsync(userId.Value, stockId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int stockId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            await _watchlistService.RemoveFromWatchlistAsync(userId.Value, stockId);
            return RedirectToAction("Index");
        }

    }
}
