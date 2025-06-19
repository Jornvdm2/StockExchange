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
        private readonly ILogger<TransactionController> _logger;

        public TransactionController(ITransactionService transactionService, PortfolioService portfolioService, ILogger<TransactionController> logger)
        {
            _transactionService = transactionService;
            _portfolioService = portfolioService;
            _logger = logger;
        }

        public async Task<IActionResult> History(string ticker)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                var stock = await _portfolioService.GetStockWithOwnerAsync(userId, ticker);
                if (stock == null)
                {
                    return NotFound();
                }

                var transactions = await _transactionService.GetTransactionsForUserStockAsync(userId.Value, stock.Id);
                ViewBag.Ticker = ticker;
                return View(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving transaction history for user {UserId} and ticker {Ticker}", userId, ticker);
                ModelState.AddModelError("", "We're experiencing technical issues while retrieving your transactions. Please try again later.");
                return View();
            }
        }
    }
}
