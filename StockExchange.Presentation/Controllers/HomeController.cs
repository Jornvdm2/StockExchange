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

        public IActionResult Index()
        {

            int? userId = HttpContext.Session.GetInt32("UserId");
            string role = HttpContext.Session.GetString("Role");

            if (userId != null && role == "admin")
            {
                return RedirectToAction("Users", "User");
            }

            return View();
        }

        public async Task<IActionResult> Search(string query)
        {
            var viewModel = new SearchViewModel();

            try
            {
                var userId = HttpContext.Session.GetInt32("UserId");

                if (string.IsNullOrWhiteSpace(query))
                {
                    ModelState.AddModelError(string.Empty, "Please enter a search term.");
                    return View(viewModel);
                }

                var results = (await _stockService.SearchStocksAsync(query)).ToList();
                viewModel.SearchResults = results;

                if (userId != null)
                {
                    var watchlist = await _watchlistService.GetWatchlistAsync(userId.Value);
                    viewModel.WatchedStockIds = watchlist.Stocks.Select(s => s.StockId).ToHashSet();
                }
                else
                {
                    viewModel.WatchedStockIds = new HashSet<int>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during stock search for query '{Query}'", query);
                ModelState.AddModelError("", "An error occurred while searching for stocks. Please try again.");
            }

            return View(viewModel);
        }
    }
}


