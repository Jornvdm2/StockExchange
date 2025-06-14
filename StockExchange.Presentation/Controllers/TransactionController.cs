using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Business.Services;
using System.Threading.Tasks;
using StockExchange.Business.Interfaces;

namespace StockExchange.Presentation.Controllers
{
    public class TransactionController : Controller
    {
        private readonly ITransactionService _transactionService;
        private readonly PortfolioService _portfolioService;

        public TransactionController(ITransactionService transactionService, PortfolioService portfolioService)
        {
            _transactionService = transactionService;
            _portfolioService = portfolioService;
        }

        public async Task<IActionResult> History(string ticker)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            var stock = await _portfolioService.GetStockWithOwnerAsync(userId, ticker);
            if (stock == null)
            {
                return NotFound();
            }

            var transactions = await _transactionService.GetTransactionsForUserStockAsync(userId.Value, stock.Id);

            ViewBag.Ticker = ticker;
            return View(transactions);
        }
    }
}
