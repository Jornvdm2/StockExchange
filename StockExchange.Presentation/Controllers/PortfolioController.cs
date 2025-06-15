using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using System.Threading.Tasks;
using StockExchange.Business.Interfaces;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Logging;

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

        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                var portfolio = await _portfolioService.GetPortfolioAsync(userId.Value);
                return View(portfolio);
            }
            catch (MySqlException ex)
            {
                _logger.LogError(ex, "Database connection failed while retrieving portfolio for user: {UserId}", userId.Value);
                ViewBag.ErrorMessage = "Unable to load your portfolio. The service is currently unavailable.";
                return View(new Portfolio()); 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving portfolio for user: {UserId}", userId.Value);
                ViewBag.ErrorMessage = "An unexpected error occurred while loading your portfolio.";
                return View(new Portfolio()); 
            }
        }

        [HttpPost]
        public async Task<IActionResult> BuyStock(string ticker, int quantity)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                var success = await _portfolioService.BuyStockAsync(userId.Value, ticker, quantity);
                if (!success)
                {
                    ModelState.AddModelError("", "Failed to buy stock. Please check the ticker and quantity.");
                    return View();
                }
                return RedirectToAction("Index", new { userId = userId.Value });
            }
            catch (MySqlException ex)
            {
                _logger.LogError(ex, "Database connection failed during stock purchase for user: {UserId}, ticker: {Ticker}, quantity: {Quantity}",
                    userId.Value, ticker, quantity);
                ModelState.AddModelError("", "Stock purchase service is currently unavailable. Please try again later.");
                return View();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid stock purchase attempt for user: {UserId}, ticker: {Ticker}, quantity: {Quantity}",
                    userId.Value, ticker, quantity);
                ModelState.AddModelError("", "Invalid stock ticker or quantity. Please check your input.");
                return View();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Stock purchase failed for user: {UserId}, ticker: {Ticker}, quantity: {Quantity}",
                    userId.Value, ticker, quantity);
                ModelState.AddModelError("", "Unable to complete stock purchase. You may have insufficient funds or the stock may be unavailable.");
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during stock purchase for user: {UserId}, ticker: {Ticker}, quantity: {Quantity}",
                    userId.Value, ticker, quantity);
                ModelState.AddModelError("", "An unexpected error occurred during stock purchase. Please try again later.");
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> SellStock(string ticker, int quantity)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                await _portfolioService.SellStockAsync(userId.Value, ticker, quantity);
                return RedirectToAction("Index", "Portfolio");
            }
            catch (MySqlException ex)
            {
                _logger.LogError(ex, "Database connection failed during stock sale for user: {UserId}, ticker: {Ticker}, quantity: {Quantity}",
                    userId.Value, ticker, quantity);
                TempData["ErrorMessage"] = "Stock sale service is currently unavailable. Please try again later.";
                return RedirectToAction("Index", "Portfolio");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid stock sale attempt for user: {UserId}, ticker: {Ticker}, quantity: {Quantity}",
                    userId.Value, ticker, quantity);
                TempData["ErrorMessage"] = "Invalid stock ticker or quantity. Please check your input.";
                return RedirectToAction("Index", "Portfolio");
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Stock sale failed for user: {UserId}, ticker: {Ticker}, quantity: {Quantity}",
                    userId.Value, ticker, quantity);
                TempData["ErrorMessage"] = "Unable to complete stock sale. You may not own enough shares of this stock.";
                return RedirectToAction("Index", "Portfolio");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during stock sale for user: {UserId}, ticker: {Ticker}, quantity: {Quantity}",
                    userId.Value, ticker, quantity);
                TempData["ErrorMessage"] = "An unexpected error occurred during stock sale. Please try again later.";
                return RedirectToAction("Index", "Portfolio");
            }
        }
    }
}