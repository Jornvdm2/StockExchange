using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using StockExchange.Presentation.Models;

namespace StockExchange.Presentation.Controllers
{
    public class PortfolioController : Controller
    {
        private readonly PortfolioService _portfolioService;
        private readonly ILogger<PortfolioController> _logger;

        public PortfolioController(PortfolioService portfolioService, ILogger<PortfolioController> logger)
        {
            _portfolioService = portfolioService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                var portfolio = await _portfolioService.GetPortfolioAsync(userId.Value);
                return View(portfolio);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving portfolio for user {UserId}", userId);
                ModelState.AddModelError("", "An unexpected error occurred while loading your portfolio.");
            }

            return View(new Portfolio());
        }

        [HttpPost]
        public async Task<IActionResult> BuyStock(string ticker, int quantity)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                var success = await _portfolioService.BuyStockAsync(userId.Value, ticker, quantity);
                if (!success)
                {
                    ModelState.AddModelError("", "Failed to buy stock. Please check the ticker and quantity.");
                }
                else
                {
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during BuyStock for user {UserId}, ticker {Ticker}, qty {Quantity}", userId, ticker, quantity);
                ModelState.AddModelError("", "An unexpected error occurred during the stock purchase.");
            }

            var portfolio = await _portfolioService.GetPortfolioAsync(userId.Value);
            var holding = portfolio.Holdings.FirstOrDefault(h => h.Ticker == ticker);

            var model = new StockDetailViewModel
            {
                Ticker = ticker,
                QuantityOwned = holding?.Quantity ?? 0
            };

            return View("Buy", model);
        }


        [HttpPost]
        public async Task<IActionResult> SellStock(string ticker, int quantity)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                await _portfolioService.SellStockAsync(userId.Value, ticker, quantity);
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "SellStock failed for user {UserId}, ticker {Ticker}, qty {Quantity}", userId, ticker, quantity);
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during SellStock for user {UserId}, ticker {Ticker}, qty {Quantity}", userId, ticker, quantity);
                ModelState.AddModelError("", "An unexpected error occurred during the stock sale.");
            }

            var portfolio = await _portfolioService.GetPortfolioAsync(userId.Value);
            var holding = portfolio.Holdings.FirstOrDefault(h => h.Ticker == ticker);

            var model = new StockDetailViewModel
            {
                Ticker = ticker,
                QuantityOwned = holding?.Quantity ?? 0
            };

            return View("Sell", model);
        }

    }
}