using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using StockExchange.Presentation.Models;
using System.Diagnostics;
using System.Threading.Tasks;

namespace StockExchange.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly StockService _stockService;
        private readonly WatchlistService _watchlistService;

        public HomeController(StockService stockService, WatchlistService watchlistService)
        {
            _stockService = stockService;
            _watchlistService = watchlistService;
        }

        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string role = HttpContext.Session.GetString("Role");

            if (userId != null && role == "admin")
            {
                return RedirectToAction("Users", "User");
            }

            if (userId != null)
            {
                var watchlist = await _watchlistService.GetWatchlistAsync(userId.Value);
                ViewBag.WatchlistPreview = watchlist.Stocks.Take(5).ToList();
            }

            return View();
        }

        public async Task<IActionResult> Search(string query)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            var results = string.IsNullOrWhiteSpace(query)
                ? new List<Stock>()
                : (await _stockService.SearchStocksAsync(query)).ToList(); 

            var watchedIds = new HashSet<int>();

            if (userId != null)
            {
                var watchlist = await _watchlistService.GetWatchlistAsync(userId.Value);
                watchedIds = watchlist.Stocks.Select(s => s.StockId).ToHashSet();
            }

            var viewModel = new SearchViewModel
            {
                SearchResults = results,
                WatchedStockIds = watchedIds
            };

            return View(viewModel);
        }

    }
}


