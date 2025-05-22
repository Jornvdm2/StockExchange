using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Data.Interfaces;
using System.Threading.Tasks;
using StockExchange.Business.Interfaces;

namespace StockExchange.Presentation.Controllers
{
    public class PortfolioController : Controller
    {
        private readonly IPortfolioService _portfolioService;

        public PortfolioController(IPortfolioService portfolioService)
        {
            _portfolioService = portfolioService;
        }

        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            var portfolio = await _portfolioService.GetPortfolioAsync(userId.Value);
            return View(portfolio);
        }

        [HttpPost]
        public async Task<IActionResult> BuyStock(string ticker, int quantity)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            var success = await _portfolioService.BuyStockAsync(userId.Value, ticker, quantity);

            if (!success)
            {
                ModelState.AddModelError("", "Failed to buy stock. Please check the ticker and quantity.");
                return View();
            }

            return RedirectToAction("Index", new { userId = userId.Value });
        }

        [HttpPost]
        public async Task<IActionResult> SellStock(string ticker, int quantity)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }
            await _portfolioService.SellStockAsync(userId.Value, ticker, quantity);
            return RedirectToAction("Index", "Portfolio");
        }
    }
}

    
