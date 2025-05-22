using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Data.Interfaces;
using System.Threading.Tasks;

namespace StockExchange.Presentation.Controllers
{
    public class PortfolioController : Controller
    {
        private readonly PortfolioService _portfolioService;
        private readonly IStockRepository _stockRepository;

        public PortfolioController(PortfolioService portfolioService, IStockRepository stockRepository)
        {
            _portfolioService = portfolioService;
            _stockRepository = stockRepository;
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
            var stock = await _stockRepository.GetStockByTickerAsync(ticker);

            if (stock == null)
            {
                ModelState.AddModelError("", "Invalid stock ticker.");
                return View();
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User"); 
            }

            await _portfolioService.BuyStockAsync(userId.Value, stock.Id, quantity);

            return RedirectToAction("Index", new { userId = userId.Value });
        }


    }
}
