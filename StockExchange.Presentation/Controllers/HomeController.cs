using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using StockExchange.Presentation.Models;
using System.Diagnostics;

namespace StockExchange.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly StockService _stockService;
        private readonly WatchlistService _watchlistService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            StockService stockService,
            WatchlistService watchlistService,
            ILogger<HomeController> logger)
        {
            _stockService = stockService;
            _watchlistService = watchlistService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");
                string role = HttpContext.Session.GetString("Role");

                if (userId != null && role == "admin")
                {
                    return RedirectToAction("Users", "User");
                }
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading home page for user session.");
                return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }

        public async Task<IActionResult> Search(string query)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during stock search for query '{Query}'", query);
                return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }
    }
}


